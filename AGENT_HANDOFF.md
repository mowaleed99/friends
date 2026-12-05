# AGENT HANDOFF — Friends (Computer Shop POS & Accounting)

This document is a complete technical handoff for any AI coding agent or developer continuing work on **Friends**.

---

## 1. Business Context & Constraints
- **Target Business:** Computer sales & repair shop in **Oman**.
- **Currency:** Omani Rial (`ر.ع.` / `OMR`), formatted to **3 decimal places** (`N3`).
- **Tax (VAT):** `5%` VAT, controlled by a toggle in **Settings** (`SettingsService.IsVatEnabled`).
- **Legacy Reference:** Originally inspired by a legacy `.NET Framework 4.0` WinForms/VB.NET app (`Sword.exe`). The original folder on `D:\` must **never** be modified. A decompiled reference (`sword-src`) may be provided separately on a flash drive.
- **UX Goal:** Clean, modern, keyboard-first POS/accounting UI (inspired by "Sahl" / سهل) with `F1`–`F9` navigation shortcuts and `Tab` form flow.

---

## 2. Tech Stack & Build Commands
- **Framework:** `.NET 8.0` (`net8.0-windows`), **WPF**.
- **Database:** Local **SQLite** (`Microsoft.Data.Sqlite` v`8.0.11`), stored at `AppDomain.CurrentDomain.BaseDirectory\Data\Friends.db` (auto-created on startup).
- **Build & Run:**
  ```powershell
  dotnet restore
  dotnet build -c Release
  # Output: bin\Release\net8.0-windows\Friends.exe
  ```

---

## 3. Project Structure & File Map

### Core
- `Friends.csproj` — `net8.0-windows`, `UseWPF=true`, `Microsoft.Data.Sqlite 8.0.11`.
- `App.xaml` / `App.xaml.cs` — Global color palette (`BgPrimary`, `BgSidebar`, `BgCard`, `AccentBlue`, `AccentGreen`, `TextPrimary`, `TextSecondary`, `BorderLight`), `NavButtonStyle`, `PrimaryButtonStyle`, and default `Resources/Strings.ar.xaml`.
- `MainWindow.xaml` / `MainWindow.xaml.cs` — Sidebar navigation, language toggle button, `Window_PreviewKeyDown` handling `F1`–`F9` shortcuts:
  - `F1`: `DashboardView`
  - `F2`: `SalesView`
  - `F3`: `InventoryView`
  - `F4`: `SuppliersView`
  - `F5`: `CustomersView`
  - `F6`: `RepairsView`
  - `F7`: `ExpensesView`
  - `F8`: `AccountsView`
  - `F9`: `ReportsView`

### Models (`Models/AccountingModels.cs`)
- `InvoiceRecord` (`Id`, `CustomerName`, `Date`, `Total`, `Profit`, `Type`)
- `InventoryItem` (`Id`, `Name`, `Category`, `BuyPrice`, `Price`, `Qty`)
- `CapitalEntry` (`Id`, `Description`, `Date`, `Amount`, `EntryType`)
- `FixedAsset` (`Id`, `Name`, `PurchaseDate`, `Cost`, `AnnualRate`, computed `MonthlyDepreciation`, `AccumulatedDepreciation`, `BookValue`)
- `ExpenseEntry` (`Id`, `Description`, `Date`, `Category`, `Amount`)
- `Supplier` (`Id`, `Name`, `Phone`, `Balance`)
- `InvoiceLine` (`ItemId`, `ItemName`, `Qty`, `BuyPrice`, `SellPrice`, computed `LineTotal`, `LineProfit`)
- `RepairTicket` (`Id`, `CustomerName`, `Phone`, `Device`, `Issue`, `Status`, `Cost`, `Date`)
- `Partner` (`Id`, `Name`, `SharePercent`, `CapitalPaid`)
- `Customer` (`Id`, `Name`, `Phone`, `Balance`)
- `Employee` (`Id`, `Name`, `Role`, `BaseSalary`, `Bonus`, `Deductions`, computed `NetSalary`)
- `ContractRecord` (`Id`, `CustomerName`, `Title`, `TotalAmount`, `PaidAmount`, computed `Remaining`, `NextDueDate`)

### Services (`Services/`)
- `DatabaseService.cs` — Auto-creates SQLite tables (`Items`, `Invoices`, `CapitalEntries`, `FixedAssets`, `Expenses`, `Suppliers`, `Repairs`, `Partners`, `Customers`, `Employees`, `Contracts`) and provides all CRUD + `DeductItemQty` / `AddItemQty` / `GetAccounts()`.
- `LocalizationService.cs` — Dynamically swaps `Resources/Strings.ar.xaml` (RTL) and `Resources/Strings.en.xaml` (LTR) at runtime.
- `SettingsService.cs` — Holds `IsVatEnabled`, `VatRate`, `Currency`, `ReceiptPrinter`, `BarcodePrinter`, `ReportPrinter`.

### Views (`Views/`)
- `DashboardView` — Live KPIs + Low Stock Alerts (`Qty <= 3`).
- `SalesView` — Multi-line POS cart, `5% VAT` calculation, saves invoice & deducts inventory.
- `InventoryView` — Add items, live search, CSV template download (`sep=,`) & CSV import.
- `SuppliersView` — Add suppliers + Purchase Order stock-in (`AddItemQty`).
- `CustomersView` — Customer & debt tracking.
- `RepairsView` — Computer repair tickets.
- `CapitalView` — Tabbed UI: Tab 1 (Partners & Capital), Tab 2 (Setup & Fixed Assets Depreciation with `DatePicker`).
- `HRView` — Employees, salaries, bonuses, deductions.
- `ContractsView` — Installment & monthly maintenance contracts.
- `ExpensesView` — Daily shop expenses.
- `AccountsView` — General Ledger summary.
- `ReportsView` — Revenue, expenses, accumulated depreciation, net profit, and partner profit-share distribution.
- `SettingsView` — `5% VAT` toggle, Windows printer selection (`LocalPrintServer`), DB connection test.

---

## 4. Recommended Next Steps for Continuing Agent
1. **Persist Settings:** Save `SettingsService` values (`IsVatEnabled`, printers) into a `Settings` table in `Friends.db` so they persist across restarts.
2. **Edit & Delete CRUD:** Add Edit/Delete buttons to DataGrids in `InventoryView`, `CustomersView`, `SuppliersView`, `RepairsView`.
3. **Printing:** Implement receipt & A4 invoice printing using `SettingsService.ReceiptPrinter` / `ReportPrinter`.
4. **Native `.xlsx` Import/Export:** Optionally add `ClosedXML` for native `.xlsx` Excel support.
