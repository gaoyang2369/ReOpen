[CmdletBinding()]
param([switch]$DocsOnly)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path

function Get-TestIds([string]$Path) {
    $body = Get-Content -Raw -Encoding UTF8 -LiteralPath $Path
    foreach ($row in [regex]::Matches($body, '(?m)^\|\s*(T\d{2,})\s*\|')) {
        $row.Groups[1].Value
    }
}

function Test-ProjectDocs {
    $namePattern = '^\d{4}-\d{2}-\d{2}-\d{3}-[a-z0-9]+(-[a-z0-9]+)*\.md$'
    $map = Get-Content -Raw -Encoding UTF8 -LiteralPath 'docs/README.md'
    $files = @(Get-Item -LiteralPath 'AGENTS.md','README.md','docs/AGENTS.md','docs/README.md')
    foreach ($category in 'intent','product','architecture','plans','progress','evidence') {
        $pages = @(Get-ChildItem -LiteralPath "docs/$category" -Filter '*.md' -File)
        if (!$pages.Count) { throw "No documents in $category" }
        foreach ($page in $pages) {
            if ($page.Name -cnotmatch $namePattern) { throw "Invalid document name: $page" }
            if ($category -ne 'evidence' -and !$map.Contains("$category/$($page.Name)")) {
                throw "Missing map entry: $page"
            }
        }
        $files += $pages
    }
    foreach ($page in $files) {
        $body = Get-Content -Raw -Encoding UTF8 -LiteralPath $page.FullName
        foreach ($link in [regex]::Matches($body, '\]\(([^)]+)\)')) {
            $target = $link.Groups[1].Value.Split('#')[0]
            if (!$target -or $target -match '^https?://') { continue }
            if (!(Test-Path -LiteralPath (Join-Path $page.DirectoryName $target))) {
                throw "Missing link in $($page.Name): $target"
            }
        }
    }
    $plans = @(Get-ChildItem docs/plans -File -Filter '*.md')
    $progress = @(Get-ChildItem docs/progress -File -Filter '*.md')
    if ($plans.Count -ne $progress.Count) { throw 'Plan/progress file count mismatch.' }
    if (@($plans | Group-Object { $_.Name.Substring(0,14) } | Where-Object Count -gt 1).Count) {
        throw 'Duplicate plan ID.'
    }
    foreach ($plan in $plans) {
        $path = "docs/progress/$($plan.Name)"
        $ids = @(Get-TestIds $plan.FullName)
        $actual = @(Get-TestIds $path)
        if (!$ids.Count -or $ids.Count -ne @($ids | Sort-Object -Unique).Count -or
            ($ids -join ',') -ne ($actual -join ',')) { throw "Test ID mismatch: $path" }
        $lines = Get-Content -Encoding UTF8 -LiteralPath $path
        $done = $lines -match '^\*\*Status:\*\* Done\b'
        foreach ($line in $lines) {
            if ($line -match '^\|\s*T\d+\s*\|' -and
                $line -notmatch '^\|\s*T\d+\s*\|\s*(Pending|Running|Passed|Failed|Blocked)\s*\|') {
                throw "Invalid test status in $path"
            }
            if ($done -and $line -match '^\|\s*T\d+\s*\|' -and $line -notmatch '^\|\s*T\d+\s*\|\s*Passed\s*\|') {
                throw "Completed plan has unfinished tests in $path"
            }
            if ($line -match '^\|\s*(T\d+)\s*\|\s*(Passed|Failed)\s*\|') {
                $test = $Matches[1]
                if ($line -notmatch '\]\(\.\./evidence/([^)/]+\.md)(#[^)]*)?\)') {
                    throw "Missing evidence for $test in $path"
                }
                $record = Get-Content -Encoding UTF8 -Raw -LiteralPath "docs/evidence/$($Matches[1])"
                if (!$record.Contains("../plans/$($plan.Name)") -or !$record.Contains($test)) {
                    throw "Incorrect evidence for $test in $path"
                }
            }
        }
    }
    Write-Output "PASS $($files.Count) Markdown files, relative links and $($plans.Count) plan/progress pairs."
}

function Test-ProjectReferences {
    $graph = @{
        'ReOpen.Core' = @()
        'ReOpen.Windows' = @('ReOpen.Core')
        'ReOpen.App' = @('ReOpen.Core','ReOpen.Windows')
        'ReOpen.Checks' = @('ReOpen.Core')
    }
    [xml]$solution = Get-Content -Raw ReOpen.slnx
    $projects = @($solution.SelectNodes('//Project'))
    $names = @($projects | ForEach-Object { [IO.Path]::GetFileNameWithoutExtension($_.Path) })
    if (Compare-Object @($graph.Keys) $names) { throw 'Unexpected solution projects.' }
    foreach ($entry in $projects) {
        $name = [IO.Path]::GetFileNameWithoutExtension($entry.Path)
        [xml]$xml = Get-Content -LiteralPath $entry.Path -Raw
        $refs = @($xml.SelectNodes('//ProjectReference') | ForEach-Object {
            [IO.Path]::GetFileNameWithoutExtension($_.Include)
        })
        if (($refs | Sort-Object) -join ',' -ne ($graph[$name] -join ',')) {
            throw "Unexpected project references in $name"
        }
        if ($name -eq 'ReOpen.Core' -and $xml.Project.PropertyGroup.TargetFramework -ne 'net10.0') {
            throw 'Core must stay portable.'
        }
    }
    Write-Output 'PASS Solution membership and project reference boundaries.'
}

function Invoke-ReOpenBuild {
    $local = Join-Path $root '.tools/dotnet/dotnet.exe'
    if (!(Test-Path -LiteralPath $local)) {
        $common = git rev-parse --path-format=absolute --git-common-dir
        if (!$LASTEXITCODE) { $local = Join-Path (Split-Path $common) '.tools/dotnet/dotnet.exe' }
    }
    $sdk = if (Test-Path -LiteralPath $local) { $local } else {
        (Get-Command dotnet -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1).Source
    }
    if (!$sdk) { throw 'Install the .NET 10 SDK or extract it under .tools/dotnet.' }
    $vars = @{
        DOTNET_CLI_HOME = (Join-Path $root '.artifacts/cli')
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
        DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
        NUGET_PACKAGES = (Join-Path $root '.artifacts/packages')
        DOTNET_NOLOGO = '1'
        DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
        DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
    }
    $saved = @{}
    try {
        foreach ($key in $vars.Keys) {
            $saved[$key] = [Environment]::GetEnvironmentVariable($key)
            [Environment]::SetEnvironmentVariable($key, $vars[$key])
        }
        & $sdk --version
        if ($LASTEXITCODE) { throw 'A stable .NET 10 SDK is required.' }
        & $sdk restore ReOpen.slnx --configfile NuGet.Config --nologo
        if ($LASTEXITCODE) { throw 'Offline restore failed.' }
        & $sdk build ReOpen.slnx -c Release --no-restore --nologo
        if ($LASTEXITCODE) { throw 'Release build failed.' }
        & $sdk 'tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll'
        if ($LASTEXITCODE) { throw 'Synthetic smoke checks failed.' }
        foreach ($suite in 'Windows', 'Preview', 'Discovery', 'Snapshot', 'SnapshotStore', 'History', 'Recording',
                           'Entry', 'Comparison', 'SnapshotPreview') {
            $project = "tests/ReOpen.$suite.Checks/ReOpen.$suite.Checks.csproj"
            & $sdk restore $project --configfile NuGet.Config --nologo
            if ($LASTEXITCODE) { throw "$suite checks restore failed." }
            & $sdk run --project $project -c Release --no-restore
            if ($LASTEXITCODE) { throw "$suite checks failed." }
        }
    }
    finally {
        foreach ($key in $saved.Keys) { [Environment]::SetEnvironmentVariable($key, $saved[$key]) }
    }
}

Push-Location $root
try {
    Test-ProjectDocs
    if (!$DocsOnly) {
        Test-ProjectReferences
        Invoke-ReOpenBuild
    }
}
finally { Pop-Location }
