# PEEVEE OHC Management System

Desktop management application (`OHC_Management_Sys`) for the **OH-Crane Positioning Management System** (Pee Vee Textiles Ltd.).

## Project Structure

- `Project/OHC_Management_Sys/` — Main Visual Basic .NET (`.NET Framework 3.5`) Windows Forms desktop application:
  - `MDI.vb` — Main MDI parent window (`Master`, `Operate`, `Report`, `Request Deletion`, `Exit`).
  - `frmArticleMaster.vb` — Article / Sort Master management (`Article` table).
  - `frmOHControlPanel.vb` & `ModbusTCP.vb` — Crane operation & PLC communication over Modbus TCP.
  - `frmLoomRollReport.vb` (`rptLoomRollReport.rdlc`) — Loom Roll Barcode Report (Date-wise, Loom-wise, Sort-wise).
  - `frmAutoDoffReport.vb` (`rptAutoDoffReport.rdlc`) — Auto Doff Report (`OHCompleted_Request_Data`).
  - `frmrequestdeletion.vb` — Request deletion screen.
  - `frmPrint.vb` — ReportViewer display form.
- `DB/` — SQL Server database files (`PeeveeOHCPosSystem1.mdf`, `PeeveeOHCPosSystem1_log.ldf`).
- `DOC/` — Technical documentation (`Technical module.docx`).

## Database Configuration (`OHC_Management_Sys.exe.config`)

The application uses two SQL Server connection keys in `<appSettings>`:

- **`con`** → `PeeveeTex` database (used by **Loom Roll Barcode Report** and **Sort Master**).
- **`conL`** → `PeeveeOHCPosSystem1` database (used by **Crane Operate**, **Auto Doff Report**, and **Request Deletion**).

PLC IP addresses are configured via `PLCIPA`, `PLCIPB`, and `PLCIPC`.

## Requirements

- Windows with **.NET Framework 3.5**
- **SQL Server** (`PeeveeTex` and `PeeveeOHCPosSystem1` databases)
- **Microsoft ReportViewer 2010** assemblies (`Microsoft.ReportViewer.Common.dll`, `Microsoft.ReportViewer.WinForms.dll`, `Microsoft.ReportViewer.ProcessingObjectModel.dll` — included in `bin/Debug/`)
- **Visual Studio / MSBuild** to build `Project/OHC_Management_Sys/OHC_Management_Sys.sln`
