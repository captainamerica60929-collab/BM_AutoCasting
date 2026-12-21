# Change Log (append-only)

## CHG-20261218-001  |  2026-12-18 11:35 +05:30  |  Status: APPLIED
- Requested by: user
- Approved at: 2026-12-18 11:35 +05:30
- Goal: Set up the workspace change-control system (`GEMINI.md`, `.agent/RULES.md`, `.agent/CHANGELOG.md`, `.agent/PROJECT_FLOW.md`, and `.agent/backups/CHG-20261218-001/`).
- Reverts: none

### Changes
| # | Action | Old path | New path | Backup location |
|---|--------|----------|----------|-----------------|
| 1 | CREATE | (none) | `d:\Projects\BM AutoCasting\New solution\New\GEMINI.md` | (new file) |
| 2 | CREATE | (none) | `d:\Projects\BM AutoCasting\New solution\New\.agent\RULES.md` | (new file) |
| 3 | CREATE | (none) | `d:\Projects\BM AutoCasting\New solution\New\.agent\CHANGELOG.md` | (new file) |
| 4 | CREATE | (none) | `d:\Projects\BM AutoCasting\New solution\New\.agent\PROJECT_FLOW.md` | (new file) |
| 5 | CREATE | (none) | `d:\Projects\BM AutoCasting\New solution\New\.agent\backups\CHG-20261218-001\` | (backup folder) |

### Commands run
`New-Item -ItemType Directory -Force -Path "d:\Projects\BM AutoCasting\New solution\New\.agent\backups\CHG-20261218-001"`

### Summary of change
Initialized the workspace governance and change-control structure with `GEMINI.md`, `.agent/RULES.md`, append-only `.agent/CHANGELOG.md`, living `.agent/PROJECT_FLOW.md`, and `.agent/backups/CHG-20261218-001/`.

### Revert steps
1. Remove `d:\Projects\BM AutoCasting\New solution\New\GEMINI.md`.
2. Remove `d:\Projects\BM AutoCasting\New solution\New\.agent\` directory.

### Project flow updated
Yes (initial creation of `.agent/PROJECT_FLOW.md` by `CHG-20261218-001`)

## CHG-20261219-001  |  2026-12-19 10:34 +05:30  |  Status: APPLIED
- Requested by: user
- Approved at: 2026-12-19 10:34 +05:30
- Goal: Add `.gitignore` rules for `packages/` and `*.rar` (alongside `bin/`, `obj/`, `.vs/`), untrack build/package artifacts from `New_Solu` while preserving files on disk, re-merge into `main`, and push to `origin/main`.
- Reverts: none

### Changes
| # | Action | Old path | New path | Backup location |
|---|--------|----------|----------|-----------------|
| 1 | EDIT | `.gitignore` | (same) | `.agent/backups/CHG-20261219-001/.gitignore` |
| 2 | COMMAND | `New_Solu` (`9883a53`) | `New_Solu` (`a3c2254`, without `packages/`, `ERP/bin/`, `ERP/obj/`, `.vs/`) | `backup/New_Solu-20261218` |
| 3 | COMMAND | `origin/main` (`2cee1c4`) | `main` (merged `a3c2254` + pushed to `origin/main`) | `backup/origin-main-20261218` |
| 4 | EDIT | `.agent/CHANGELOG.md` | (same) | `.agent/backups/CHG-20261219-001/CHANGELOG.md` |
| 5 | EDIT | `.agent/PROJECT_FLOW.md` | (same) | `.agent/backups/CHG-20261219-001/PROJECT_FLOW.md` |

### Commands run
1. `git checkout New_Solu; git reset --soft 400cf60`
2. `git rm -rf --cached --ignore-unmatch packages ERP/bin ERP/obj .vs`
3. `git add .gitignore GEMINI.md .agent/ ERP/Production/Production_request.cs ERP/App.config "ERP/Crystal/CrystalReport1 - Copy.rpt" ERP/Transaction/Purchase_Order.cs`
4. `git commit --amend -m "Initial .NET project setup (excluding packages, bin, obj, .vs)"`
5. `git checkout -B main origin/main`
6. `git merge New_Solu --allow-unrelated-histories -X theirs -m "Merge New_Solu into main (CHG-20261219-001)"`
7. `git add .agent/CHANGELOG.md .agent/PROJECT_FLOW.md; git commit -m "Log CHG-20261219-001 in CHANGELOG and PROJECT_FLOW"`
8. `git push --progress origin main`

### Summary of change
Added `packages/`, `**/packages/`, and `*.rar` to `.gitignore`, untracked `packages/`, `ERP/bin/`, `ERP/obj/`, and `.vs/` from git history (keeping all files on disk for local builds) so the repository complies with GitHub's 100 MB file-size limit, re-merged `New_Solu` into `main`, and pushed to `origin/main`.

### Revert steps
1. Restore local `New_Solu`: `git checkout New_Solu; git reset --hard backup/New_Solu-20261218`
2. Restore `.gitignore`: copy `.agent/backups/CHG-20261219-001/.gitignore` to `.gitignore`
3. Restore remote `origin/main`: `git push origin backup/origin-main-20261218:main --force`

### Project flow updated
Yes (updated `Last updated`, `packages/` note, and `Change history pointers` for `CHG-20261219-001`)
