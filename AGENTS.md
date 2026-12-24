# ReOpen contributor instructions

## Project identity

ReOpen is a local, per-user Windows 11 utility for people who forget which tools they had running before a reboot. Its first release should remember applications, including tray-only utilities, and reopen missing ones after sign-in. Recovery is an application-level operation. Window layouts, browser tabs, unsaved buffers, memory images and system rollback are outside v1.

The repository starts with a buildable shell. Check the active progress record before assuming a capability exists. Use English for code, documentation, agent instructions and commit messages. Reply to the user in their language.

## Start here

- [Documentation map and current work](docs/README.md)
- [Planning, test IDs, evidence and handoff rules](docs/AGENTS.md)
- [Build and verification](README.md)

## Engineering boundaries

- Keep application identity and recovery decisions in Core, OS calls in Windows and composition in App. Keep discovery read-only until a separate plan authorizes a state change.
- A process is evidence that an app may be present. Never replay a raw process list or untrusted command line. Do not install startup tasks, reboot, kill processes or launch real user apps during routine checks.
- Use synthetic fixtures. Do not commit machine paths, real process inventories, personal data, secrets or generated build output.

## Git ownership and completion

1. Inspect `git status --short --branch` and `git worktree list`. Preserve unrelated changes. Do not reset, stash or amend someone else's work.
2. Register the plan and tests before implementation. For independent concurrent plans, use one branch and one linked worktree per plan. Use `plan/<date>-<nnn>-<slug>`. The first repository bootstrap is on main.
3. Run `./eng/verify.ps1` and the plan-specific tests. Record the actual observations, limitations and next action. A build does not prove recovery.
4. Stage owned paths explicitly. Review `git diff --cached --stat`, the full `git diff --cached` and `git diff --cached --check`. Check scope, privacy, test coverage, links and generated files. Resolve findings and repeat affected checks. If unrelated changes are staged, isolate your work.
5. After successful review, commit automatically without asking the user to do it. Use a scoped Conventional Commit such as `feat(discovery): classify tray utilities`. Include the plan ID and evidence path in the body. Verify the resulting commit and status. Report the commit, tests and any blockers. Never push, publish or merge into main without authorization.
