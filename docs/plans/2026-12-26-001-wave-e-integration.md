# Wave E integration · 2026-12-26-001

[Progress](../progress/2026-12-26-001-wave-e-integration.md) · [Review](../evidence/2026-12-26-002-wave-e-recheck-01.md) · [Map](../README.md)

Verify 011, corrected 016 and 018 on main. Own only the integration records, map, status, handoffs and 017 acceptance guidance on `plan/2026-12-26-001-wave-e-integration` in `../ReOpen-integration-E-001`. Use synthetic inputs and intercept every request. Leave live acceptance to 017.

| Test | Task | Required observation |
| --- | --- | --- |
| T01 | Audit PRs and main | Each parent and full object delta matches the reviewed input. |
| T02 | Verify an exact main export | Match Git blobs, run both verifier modes and both Wave E Release suites. |
| T03 | Repeat joint regression | Confirm preservation, simulated comparison, late proof changes, one-shot requests and refresh. |

Hold dispatch and retain worktrees on failure. After success repeat checks on the final documentation merge, verify the private archive and remove only merged, clean Wave E worktrees and branches.
