<div align="center">

# LifeBalance

**Personal Productivity & Finance Desktop Application**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Avalonia UI](https://img.shields.io/badge/Avalonia_UI-11.3.23-8B44AC?style=for-the-badge&logo=avaloniaui&logoColor=white)](https://avaloniaui.net/)
[![Entity Framework Core](https://img.shields.io/badge/EF_Core-10.0.0-2563EB?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2017+-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Platform](https://img.shields.io/badge/OS-Windows_10%2F11-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://www.microsoft.com/windows)

</div>

---

## Overview

**LifeBalance** is a cross-layer desktop application built with **C#**, **Avalonia UI (MVVM)**, **Entity Framework Core**, and **SQL Server**. It brings personal productivity (Kanban task boards, habits, personal goals) and personal finance (accounts, transactions, planned payments, budgets, savings goals) together in a single authenticated workspace.

---

## Features

| Module | Capabilities |
|---|---|
| **Authentication** | Registration and login with salted SHA-256 password hashing, 5-attempt lockout (15 min), and per-user data isolation. |
| **Dashboard** | Real-time KPIs (total balance, monthly income/expenses, cumulative savings, active tasks & habits), budget progress bars, and upcoming payments. |
| **Kanban Tasks** | Multi-board Kanban with drag-and-drop between columns and within-column reordering, protected default columns (`À faire`, `En cours`, `Terminée`), custom column management, priorities, due dates, and linked personal goals. |
| **Habits** | Daily/weekly/monthly habit tracking, 7-day completion grid, and consecutive-day streak calculation. |
| **Personal Goals** | Long-term goals with target dates, status tracking, and linked task counts. |
| **Accounts & Categories** | Multiple financial accounts (`TND`) with calculated balances (`Initial + Income - Expense`), archiving, and shared categories (`Income`, `Expense`, `Task`). |
| **Transactions** | Categorized income/expense ledger with account, type, and month filters plus live totals. |
| **Planned Payments** | 3-column Kanban (`Planned`, `Paid`, `Cancelled`) with calculated `Due` badge and atomic, idempotent payment confirmation. |
| **Budgets & Savings** | Monthly/custom budgets with dynamic threshold indicators and savings goals fed by dated contributions. |

---

## Requirements

| Requirement | Minimum Version | Notes |
|---|---|---|
| **Operating System** | Windows 10 (1803+) / Windows 11 | Target framework is `net10.0-windows` |
| **.NET SDK** | .NET 10.0 SDK | [Download .NET SDK](https://dotnet.microsoft.com/download) |
| **Database** | SQL Server 2017 / 2019 / 2022 | Express, Developer, or LocalDB |
| **IDE (Recommended)** | JetBrains Rider 2024.1+ | Or Visual Studio 2022+ / `dotnet` CLI |

---

## Installation & Setup (Step by Step)

### Step 1 — Clone the Repository

```bash
git clone https://github.com/imenmakni26/LifeBalance.git
cd LifeBalance
```

### Step 2 — Start SQL Server

Make sure the `MSSQLSERVER` service is running. Open **PowerShell as Administrator**:

```powershell
Set-Service -Name 'MSSQLSERVER' -StartupType Manual
Start-Service -Name 'MSSQLSERVER'
```

### Step 3 — Create the Database

Run the schema script to create `LifeBalanceDB` and all 16 tables:

```powershell
sqlcmd -S localhost -E -i "Scripts\CreateDatabase.sql"
```

### Step 4 — Verify the Connection String

Check [`LifeBalance.Avalonia/appsettings.json`](LifeBalance.Avalonia/appsettings.json):

```json
{
  "ConnectionStrings": {
    "LifeBalanceDB": "Server=localhost;Database=LifeBalanceDB;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

Update `Server=localhost` if you use a named instance (for example `.\SQLEXPRESS`).

### Step 5 — Restore & Build

```powershell
dotnet restore LifeBalance.slnx
dotnet build LifeBalance.slnx
```

---

## Running the Application

### Option A — JetBrains Rider (Recommended)

1. Open `LifeBalance.slnx` in Rider.
2. Select **`LifeBalance.Avalonia`** in the Run Configuration dropdown.
3. Press **Shift+F10** (or click **Run**).

### Option B — Command Line

```powershell
dotnet run --project "LifeBalance.Avalonia\LifeBalance.Avalonia.csproj"
```

### First Launch

1. Click **Créer un compte** to register a new user.
2. Sign in with your credentials.
3. Start by creating a financial account under **Comptes** and categories under **Catégories**.

---

## Project Structure

```text
LifeBalance/
├── LifeBalance.slnx
├── README.md
├── Scripts/
│   └── CreateDatabase.sql
└── LifeBalance.Avalonia/
    ├── LifeBalance.Avalonia.csproj
    ├── App.axaml / App.axaml.cs
    ├── Program.cs
    ├── appsettings.json
    ├── Data/
    │   ├── LifeBalanceDbContext.cs
    │   └── DbContextFactory.cs
    ├── Models/
    │   ├── Entities/Entities.cs
    │   └── DomainModels.cs
    ├── Services/
    │   ├── AuthService.cs
    │   ├── BudgetSavingsService.cs
    │   ├── CategoryService.cs
    │   ├── DashboardService.cs
    │   ├── FinanceAccountService.cs
    │   ├── HabitService.cs
    │   ├── PersonalGoalService.cs
    │   ├── TaskBoardService.cs
    │   ├── TransactionService.cs
    │   └── UserSessionService.cs
    ├── ViewModels/
    │   ├── AppServices.cs
    │   ├── ViewModelBase.cs / RelayCommand.cs
    │   ├── Auth/
    │   ├── Dashboard/
    │   ├── Finance/
    │   └── Productivity/
    ├── Converters/
    │   └── UiConverters.cs
    ├── Styles/
    │   └── Theme.axaml
    └── Views/
        ├── MainWindow.axaml
        ├── Auth/
        ├── Dashboard/
        ├── Finance/
        ├── Productivity/
        └── Shared/
```

---

## Troubleshooting

| Issue | Resolution |
|---|---|
| `Start-Service : Impossible de démarrer le service MSSQLSERVER` | Run PowerShell as **Administrator** and set `Set-Service -Name 'MSSQLSERVER' -StartupType Manual`. |
| `Login timeout expired` / SQL connection error | Confirm `MSSQLSERVER` is running (`Get-Service MSSQLSERVER`) and verify `Server=` in `LifeBalance.Avalonia/appsettings.json`. |
| `Database 'LifeBalanceDB' does not exist` | Run `sqlcmd -S localhost -E -i "Scripts\CreateDatabase.sql"`. |
