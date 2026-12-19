# Project Flow
Last updated: 2026-12-19 10:34 +05:30 by CHG-20261219-001

## 1. Project purpose
BM AutoCasting ERP (`CRM_App`) — a C# .NET Framework 4.6.1 Windows Forms desktop ERP application managing Master Data, Purchasing & Transactions, Production, Quality Control, Maintenance, Sales, Approvals, and Reporting backed by SQL Server stored procedures and Crystal Reports / Excel exports.

## 2. Folder / file map
| Path | Purpose | Depends on | Used by | Last changed (CHG-ID) |
|------|---------|------------|---------|-----------------------|
| `GEMINI.md` | Session-start instruction to enforce `.agent/RULES.md` and update logs/flow | `.agent/RULES.md` | Agent sessions | `CHG-20261218-001` |
| `.agent/RULES.md` | Mandatory approval, backup, logging, and reversibility rules | — | Agent sessions | `CHG-20261218-001` |
| `.agent/CHANGELOG.md` | Append-only audit log of all workspace changes | — | Agent / User | `CHG-20261218-001` |
| `.agent/PROJECT_FLOW.md` | Living architecture and file-flow map | — | Agent / User | `CHG-20261218-001` |
| `ERP.sln` | Visual Studio solution file for the ERP application | `ERP\ERP.csproj` | MSBuild / Visual Studio | — |
| `ERP\ERP.csproj` | Main WinForms project targeting `.NETFramework,Version=v4.6.1` (`CERP.exe`) | `packages\*`, `ERP\App.config` | `ERP.sln` | — |
| `ERP\Program.cs` | Application entry point (`Main()`), launches `LoginForm` | `ERP\LoginForm.cs` | `CERP.exe` | — |
| `ERP\App.config` | Runtime configuration, app settings, and DB connection string (redacted) | — | `dbFunctions` / `CERP.exe` | — |
| `ERP\Properties\app.manifest` | UAC execution-level manifest (`asInvoker`) | — | `ERP\ERP.csproj` | — |
| `ERP\Common\` | Shared helpers (`dbFunctions` SQL/DGV/Excel utilities) | `ERP\App.config` | All ERP modules | — |
| `ERP\Main.cs` | Top-level MDI/navigation shell hosting module menus | Module `*Menu.cs` forms | `LoginForm` / `Log1` | — |
| `ERP\Master\` | Master data forms (Items, BOM, Tool, Plant, Reference, Currency, etc.) | `ERP\Common\` | `Master_Menu` | — |
| `ERP\Transaction\` | Purchasing & inventory transactions (`Purchase_Order`, `Purchase_Order_Amendment`, `Purchase_Order_Approval`, `GRN_Approval_`, `Grin_Against_PO_Print`, etc.) | `ERP\Common\`, `ERP\Crystal\` | `Transaction_Menu`, `Apprval_Menu` | — |
| `ERP\Production\` | Production workflows (`Production_request`, `MaterialIssue_Issue`, `Production_Data_Entry`, `Melting_Logs`, `List_Route_Card`, etc.) | `ERP\Common\` | `Production_Menu`, `Transaction_Menu`, `Quality_Menu` | — |
| `ERP\Quality\` | Quality inspection & approvals (`Melting_QC_Approval`, `Final_Inspection_Entry`, etc.) | `ERP\Common\` | `Quality_Menu` | — |
| `ERP\Approvals\` | Approval queues (`ApprovalCustomers`, `ApprovalSuppliers`, `ApprovalMaterials`, `FG_Approval`, `RM_Approval`, etc.) | `ERP\Common\` | `Apprval_Menu` | — |
| `ERP\Sales\` | Sales & invoicing (`Invoice`, `Edit_Invoice`, `Delivery_Chanllan`, `Customer_complient`) | `ERP\Common\`, `ERP\Crystal\` | `Sales` menu | — |
| `ERP\Reports\` | Operational & production reports (`Production_Details`, `oa_report`, etc.) | `ERP\Common\`, `ERP\Crystal\` | Report menus | — |
| `ERP\Maintanace\` & `ERP\Machine_Maintanace\` | Preventive maintenance, breakdowns, MTTR/MTBF, PM alerts | `ERP\Common\` | Maintenance menus | — |
| `ERP\Dash_Bord\` | Dashboard alert forms (`Machine_Alreat`, `Mould_Alreat`, `RM_Alreat`, `BO_Alreat`) | `ERP\Common\` | `Main` / Dashboards | — |
| `ERP\Crystal\` | Crystal Reports `.rpt` definitions and print viewers | DataTables / SPs | Transaction & Report forms | — |
| `ERP\Settiings\` | User master, rights master, and system settings | `ERP\Common\` | Settings menu | — |
| `packages\` | NuGet package dependencies (`Aspose.PDF`, `System.Text.Json`, etc.) | — | `ERP\ERP.csproj` | — |

## 3. Main flow (how the pieces work together)
1. **Startup & Auth**: `Program.Main()` → `LoginForm` → authenticates user and loads `Main` shell.
2. **Navigation**: `Main` opens module menus (`Production_Menu`, `Transaction_Menu`, `Quality_Menu`, `Master_Menu`, etc.), which host child forms inside `BodyPanel` (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`).
3. **Data Access**: Forms call `dbFunctions` (`ERP\Common\`) to execute SQL Server stored procedures/queries configured in `ERP\App.config` and bind results to WinForms `DataGridView` controls.
4. **Reporting & Output**: Forms export grids via `dbFunctions.ExportExcel` / `Microsoft.Office.Interop.Excel` or render printouts via `ERP\Crystal\`.

## 4. Entry points and key commands
- **Entry point**: `ERP\Program.cs` → `CRM_App.Program.Main()` → `LoginForm`
- **Build (MSBuild)**: `msbuild "d:\Projects\BM AutoCasting\New solution\New\ERP.sln" /t:Build /p:Configuration=Debug /v:minimal`
- **Compile check**: `msbuild "d:\Projects\BM AutoCasting\New solution\New\ERP\ERP.csproj" /t:Compile /p:Configuration=Debug /v:minimal`
- **Output binary**: `ERP\bin\Debug\CERP.exe`

## 5. Change history pointers
- `CHG-20261219-001` — Added `packages/` and `*.rar` to `.gitignore`, untracked `packages/`, `ERP/bin/`, `ERP/obj/`, `.vs/` from git history, merged `New_Solu` into `main`, and pushed to `origin/main`.
- `CHG-20261218-002` — Initialized `main` merge attempt (`--allow-unrelated-histories -X theirs`) with backup branches `backup/New_Solu-20261218` and `backup/origin-main-20261218`.
- `CHG-20261218-001` — Initialized change-control system (`GEMINI.md`, `.agent/RULES.md`, `.agent/CHANGELOG.md`, `.agent/PROJECT_FLOW.md`, `.agent/backups/CHG-20261218-001/`).

## 6. Open items / review notes
- Pending UI alignment reviews on remaining forms (`Production_Data_Entry`, `Purchase_Order_Amendment`, `Purchase_Order_Approval`, `GRN_Approval_`, `Grin_Against_PO_Print`) if requested in future approved changes.
