# Documentation workflow

Follow the [root instructions](../AGENTS.md). Use English, UTF-8 and relative links. Keep confirmed product scope separate from design defaults and untested assumptions.

## Where information belongs

| Folder | Question answered |
| --- | --- |
| `intent/` | Whose problem are we solving and why? |
| `product/` | What behavior has been chosen, excluded or left open? |
| `architecture/` | Where does code live, which dependencies are allowed and how can it fail? |
| `plans/` | What bounded change will be delivered and how will each test pass? |
| `progress/` | Which tests are done, what is blocked and what should the next contributor do? |
| `evidence/` | What actually happened during each execution and what supports the verdict? |

## File identity

Use `YYYY-MM-DD-NNN-short-kebab-name.md` with the local creation date and a three-digit sequence. README.md and AGENTS.md are stable entry points. Reserve the next unused plan sequence for that date across active branches. Keep the original plan ID across date changes.

A plan and its single progress file share the exact basename. Give tests stable IDs such as T01 and T02, scoped to their plan. For each completed verification run, add a new dated evidence file with its own sequence, plan link, test IDs, commands, expected and observed results, limitations and verdict. Use a suffix like `project-init-run-01`. A run may cover multiple tests. Keep prior evidence when a later run supersedes it. A queued plan has no evidence until it is executed.

## Task lifecycle

1. Read the map, related decisions and current handoff. Create a plan with objective, exclusions, dependencies, branch, worktree, test table and completion criteria. Create its progress file and link both from the map. Use the [initial plan](plans/2026-12-24-001-project-init.md) and [progress record](progress/2026-12-24-001-project-init.md) as templates.
2. Transition individual tests through Pending, Running, Passed, Failed or Blocked. Keep one row per test. Record blockers and a concrete next action. Update progress at each meaningful checkpoint.
3. Run the checks. Store sanitized evidence, including failures. Link each executed test to the specific run. Document skipped checks explicitly. Avoid credentials, local usernames, raw process lists and screenshots containing private data.
4. Mark the plan Done only when all required tests pass with evidence. Preserve the plan's acceptance criteria. Explain scope changes in a dated decision. Update handoff and map, then follow the root Git review and commit procedure.

Use a line such as `**Status:** Running.` for the plan state. Each test table starts with the test ID in column one. In progress, column two holds the status and column three contains a relative evidence link for every Passed or Failed row. In the evidence file link back to the plan and mention each test ID. Run `./eng/verify.ps1 -DocsOnly` to check the links, IDs and completion rules.

## Parallel execution

Use one branch and worktree per independent plan. From the primary checkout, for example:

```powershell
git worktree add -b plan/2026-12-24-002-application-discovery ../ReOpen-002 main
```

Check existing branches and worktrees before running this example. Assign a single owner to shared changes such as contracts or the map. Agree on dependencies before parallel edits. Keep each plan's progress and evidence on its own branch. Integrate in dependency order and re-run checks after integration. Do not remove another plan's checkout.
