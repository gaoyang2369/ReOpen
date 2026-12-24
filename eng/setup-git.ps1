$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $current = git config --get core.hooksPath
    if ($LASTEXITCODE -gt 1) { throw 'Cannot read Git configuration.' }
    if ($current -and $current -ne '.githooks') {
        throw 'An existing hooksPath is configured. Preserve it and integrate the staged checks manually.'
    }
    if (-not (Test-Path -LiteralPath '.githooks/pre-commit')) { throw 'Missing pre-commit hook.' }
    git config --local core.hooksPath .githooks
    if ($LASTEXITCODE) { throw 'Cannot enable local repository hooks.' }
    Write-Output 'Enabled repository-local staged checks.'
}
finally { Pop-Location }
