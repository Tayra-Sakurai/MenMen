# MenMen

MenMen is a local-first personal finance application for Windows 11 built with **.NET 11**, **Windows App SDK**, and **WinUI**. All financial records, text embeddings, and optional machine-learning category predictions stay on your machine.

> [!NOTE]
> Early development (pre-release `1.0.0-beta.6` / manifest version `1.0.0.8`). All core pages—**Home**, **Categories**, **Financial Statuses**, **Items**, **About**, and **Settings**—are implemented, and features continue to evolve. The default application UI is currently localized in Japanese (`ja-JP`).
>
> Full user guides and development blog posts are available on the [MenMen documentation site](https://tayra-sakurai.github.io/MenMen/).

## Table of Contents

- [Features](#features)
- [Requirements](#requirements)
  - [Running the App](#running-the-app)
  - [Building from Source](#building-from-source)
- [Installation](#installation)
- [Usage](#usage)
  - [Home Dashboard](#home-dashboard)
  - [Financial Statuses (Payment Methods)](#financial-statuses-payment-methods)
  - [Categories & Budgets](#categories--budgets)
  - [Items (Income & Expenses)](#items-income--expenses)
  - [Settings](#settings)
  - [Local AI & Background Engine](#local-ai--background-engine)
  - [About & Dependencies](#about--dependencies)
- [Data Storage & Configuration](#data-storage--configuration)
- [Project Structure](#project-structure)
- [Development & Building from Source](#development--building-from-source)
- [Localization & Accessibility](#localization--accessibility)
- [Contributing](#contributing)
- [Security](#security)
- [License and Liabilities](#license-and-liabilities)

## Features

- **Local SQLite storage**: Persists categories, financial statuses (payment methods), and income/expense transactions locally via Entity Framework Core (`PurirunContext`) with soft-delete support and configurable database file location.
- **Weekly cash-flow chart**: Plots weekly income and expense totals across the current calendar year on the **Home** page.
- **Hierarchical categories & budgets**: Organize income and expense categories with parent/child relationships, assign per-category budgets with child-sum validation, and track rolling past-month actual totals (`TotalAmount`) recursively across subcategories.
- **Financial status tracking**: Track payment methods/accounts and their remaining balances calculated from recorded items.
- **Transaction recording & filtering**: Add, edit, sort, and delete income and expense entries with built-in input validation (including past date/time checks) and filtering by category and payment method.
- **Local AI embeddings with Ollama**: Generates 128-dimensional embeddings locally via [Ollama](https://ollama.com/) (`qwen3-embedding:8b`) when saving records and appends labeled item vectors for training.
- **Optional ONNX category suggestion**: When a trained `model.onnx` file is present, MenMen reorders category suggestions as you type an item name using ML.NET and ONNX Runtime, keeping any unpredicted categories appended after the predicted ones.
- **Background engine lifecycle**: Coordinates with a local Python background engine (`men-men-engine-tayra`) on launch and exit using a named mutex and stop event.
- **Built-in Voice Guide**: Plays optional debounced `.wav` audio cues (currently `ja-JP`) for annotated buttons, inputs, dropdowns, switches, and confirmation prompts across **Categories**, **Financial Statuses**, **Items** (including the item editor), **About**, and **Settings**, configurable with device selection in **Settings**.
- **Dependency transparency**: Displays SPDX package and license metadata on the **About** page using `DemaConsulting.SpdxModel`.
- **Native Windows 11 UI**: Uses WinUI with Mica backdrop, native `TableView` and `Chart` controls, Community Toolkit `SettingsCard`/`SettingsExpander`, and built-in theme resources.

## Requirements

### Running the App

- **Operating System**: Windows 11 (version 21H2 / build `10.0.22000.0` or later; Windows App SDK and .NET 11 are self-contained, so separate .NET installation is not required).
- **Ollama**: Latest version installed from the [official Ollama download page](https://ollama.com/download), running locally on `http://localhost:11434`.
- **Embedding Model**: The `qwen3-embedding:8b` model pulled in Ollama:
  ```powershell
  ollama pull qwen3-embedding:8b
  ```
- **Internet access (initial setup / upgrades)**: When MenMen exits and no engine instance is running, it installs `men-men-engine-tayra>=0.4` via `pip` into the app's local storage folder.

### Building from Source

- **Windows 11** with developer tooling for WinUI / MSIX.
- **.NET 11 SDK** (`net11.0-windows10.0.26100.0`).
- **Windows SDK Build Tools** (restored via NuGet as configured in `MenMen.slnx`).
- **Standalone Python archive** (required for packaging/running the background engine; gitignored in the repo):
  - Place `cpython-3.15.3+20261215-x86_64-pc-windows-msvc-install_only.tar.gz` from [astral-sh/python-build-standalone](https://github.com/astral-sh/python-build-standalone/releases) under `MenMen/Assets/PythonRuntime/`.
- **Signing certificate** (for MSIX packaging/signing): `MenMen/MenMen_TemporaryKey.pfx` (see `.github/workflows/release.yml` for how CI supplies it).

## Installation

Pre-built releases are distributed as signed **MSIX** packages signed with a self-signed certificate.

1. Download the latest MSIX installer and certificate file from the [Releases page](https://github.com/Tayra-Sakurai/MenMen/releases).
2. Install the certificate file into your machine's **Trusted People** or **Trusted Root Certification Authorities** store (Local Machine).
3. Run the downloaded MSIX installer to install MenMen.
4. Make sure [Ollama](https://ollama.com/) is installed, running, and has the embedding model downloaded:
   ```powershell
   ollama pull qwen3-embedding:8b
   ```

## Usage

After launching MenMen, use the left navigation pane to move between pages:

- **Home** (`ホーム`)
- **Categories** (`分類`)
- **Financial Statuses** (`残高一覧`)
- **Items** (`項目`)
- **About** (`情報`)
- **Settings** (`設定`)

### Home Dashboard

The **Home** page renders a weekly cash-flow line chart (`収支の経過`) comparing **Income** (`収入`) and **Expense** (`支出`) totals week by week (starting Sunday) across the current calendar year. Click **Load / Sync** (`同期`) to recalculate the chart on demand.

### Financial Statuses (Payment Methods)

1. Open **Financial Statuses**.
2. Use **Add** to create a new payment method/account, enter its name, and click **Save**.
3. Select an existing row and click **Invoke** to edit it, or use **Remove** (with confirmation flyout) to delete it.
4. The table displays each entry's `Id`, `Name`, and `Remainder` (balance).

### Categories & Budgets

1. Open **Categories**.
2. Switch between **Expense** (`支出`) and **Income** (`収入`) using the selector bar at the top (defaults to **Income**).
3. To create a **child category**, select its parent row in the table before clicking **Add**. Leave nothing selected to create a top-level category.
4. Click **Add** (or select a row and click **Invoke** to edit an existing category), enter a **Name** (`名称`) and **Budget** (`予算`), and click **Save** (`保存`).
   - **Budget validation**: The budget must have a numeric value and be greater than or equal to the sum of the budgets of its child categories.
5. The hierarchical table displays `Id`, `Name`, `Budget` (`予算`), and `Actual` (`実績` / `TotalAmount`), where `Actual` sums items from the past month (`DateTime > DateTime.Now.AddMonths(-1)`) plus all child category totals recursively. Column sorting and resizing are currently disabled on this table.

### Items (Income & Expenses)

1. Open **Items**.
2. Switch between **Expense** and **Income** using the selector bar.
3. Optionally choose a **Category** and/or **Payment Method** in the filter dropdowns and click **Filter** to narrow the list. Click **Load** to reload items.
4. Click **Add** (or select a row and click **Invoke**) to open the item editor (`ItemPage`):
   - **Date & Time**: Must be in the past (`DatePast` / `TimePast` validation).
   - **Category**: Select a category matching the item's expense/income type.
   - **Payment Method**: Select the financial status used for the transaction.
   - **Name**: Enter the item description. When `model.onnx` is present, changing the name triggers category reordering suggestions (predicted categories are placed first, followed by any remaining categories).
   - **Amount**: Non-negative numeric value.
5. Click **Save** to generate an embedding via Ollama, persist the item to SQLite, append a labeled training record to `data.jsonl`, and update `config.json`. Use **Delete** to soft-delete an item.

### Settings

Open **Settings** (`設定`) to configure:

- **Database file location** (`データベースファイルの場所`): Pick a custom `.db` or `.sqlite3` database file (applied on the next launch).
- **Voice Guide** (`音声読み上げ`): Enable or disable spoken `.wav` button cues, choose a Windows audio output device, and refresh the available device list.

### Local AI & Background Engine

- **Embedding generation**: When saving an item, MenMen calls Ollama at `http://localhost:11434` using `qwen3-embedding:8b` configured to output **128-dimensional** float vectors.
- **Category suggestions (optional)**: If `model.onnx` exists at `PathsConfig.OnnxFilePath`, MenMen loads it with ML.NET (`PredictionEnginePool<OnnxInput, OnnxOutput>`) expecting input column `"input"` and output column `"output"`.
- **Background engine lifecycle**:
  - On startup, `MenMenEngineManager` checks for `Local\MenMenEngineMutex`, signals `Local\MenMenEngineStopEvent` if the engine is running, and waits for it to exit cleanly before opening the database.
  - When the main window closes, if no engine instance is running, MenMen extracts the bundled CPython runtime into the app's local storage folder, installs `men-men-engine-tayra>=0.4` from `Assets/PythonModule/requirements.txt`, and runs `python -m men_men_engine_tayra`. Output and errors are written to `men_men_engine*.log` under the app's `LocalFolder\project` directory.

### About & Dependencies

Open **About** to view the bundled SPDX document (`Tayra-Sakurai_MenMen.json`) listing third-party packages and their license metadata sorted by name.

## Data Storage & Configuration

Application data is stored locally across two locations:

- **SQLite database & Python runtime**: Inside the packaged app's `ApplicationData.GetDefault().LocalFolder`:
  - `Purirun.sqlite3` — default EF Core SQLite database (migrated automatically on startup; overridable via **Settings**).
  - `python\` — extracted CPython 3.15.3 runtime.
  - `project\` — copied `requirements.txt` and `men_men_engine*.log` logs.
- **Shared ML & configuration files**: Resolved by `Purirun.Configs.PathsConfig` (created automatically on first launch) using the following environment variables, falling back to `%USERPROFILE%\Documents\MenMen`:

| Setting | Environment Variable | Default Path |
| --- | --- | --- |
| Config directory | `MEN_MEN_CONFIG_DATA_PATH` | `%USERPROFILE%\Documents\MenMen` |
| Category config file | — | `<ConfigPath>\config.json` |
| Training data directory | `MEN_MEN_DATA_PATH` | `<ConfigPath>\data` |
| Training data file | — | `<DataPath>\data.jsonl` |
| ONNX model directory | `MEN_MEN_ONNX_PATH` | `<ConfigPath>\onnx` |
| ONNX model file | — | `<OnnxPath>\model.onnx` |

## Project Structure

The solution (`MenMen.slnx`) contains two .NET projects targeting `net11.0-windows10.0.26100.0`, plus the documentation site project:

| Path | Description |
| --- | --- |
| `MenMen/` | WinUI desktop application (XAML pages, navigation, localization `.resw` files, Voice Guide services, background engine manager, SPDX dependency view). |
| `Purirun/` | Core class library containing EF Core context and migrations, models (including category budgets and rolling totals), MVVM ViewModels, messenger contracts, validation attributes, and Ollama/ONNX ML services. See [`Purirun/README.md`](./Purirun/README.md) for library API and DI setup details. |
| `docs/` | Docusaurus documentation and development blog site (`docs/docs.esproj`). See [`docs/README.md`](./docs/README.md) to run or build locally. |
| `nuget.config` | NuGet feed configuration (`nuget.org` and `CommunityToolkit-Labs` for `CommunityToolkit.Labs.*` packages). |
| `.github/workflows/` | CI workflows (`codeql.yml`, `commit_check.yml`, `githubpages.yml`, `issue_labeling.yml`, `release.yml`). |

## Development & Building from Source

Clone the repository and run the following commands from the repository root:

```powershell
# Restore dependencies
dotnet restore MenMen.slnx

# Build the WinUI app (x64 Debug; ARM64 and x86 platforms are also configured)
dotnet build MenMen -c Debug -p:Platform=x64

# Verify code formatting
dotnet format MenMen.slnx --verify-no-changes
```

To download the Python standalone runtime used by CI releases:

```powershell
mkdir MenMen/Assets/PythonRuntime
gh release download --repo astral-sh/python-build-standalone --dir MenMen/Assets/PythonRuntime --pattern "cpython-3.15.3+20261215-x86_64-pc-windows-msvc-install_only.tar.gz"
```

### Key Dependencies

- `Microsoft.WindowsAppSDK` (`2.7.1-experimental`) & `Microsoft.Windows.SDK.BuildTools.WinApp` (`0.9.0`)
- `CommunityToolkit.Mvvm` & `CommunityToolkit.WinUI.Controls.SettingsControls`
- `Microsoft.EntityFrameworkCore.Sqlite` (11.0.1)
- `Microsoft.Extensions.AI` & `OllamaSharp`
- `Microsoft.ML`, `Microsoft.Extensions.ML`, `Microsoft.ML.OnnxRuntime`, `Microsoft.ML.OnnxTransformer`
- `DemaConsulting.SpdxModel`

## Localization & Accessibility

- The default language is currently Japanese (`ja-JP`), with UI string and UI Automation (`AutomationProperties.Name` / `AutomationProperties.FullDescription`) resources stored under `MenMen/Strings/ja-JP/*.resw` and wired via `x:Uid`.
- UI changes must follow native WinUI styling, high-contrast compatibility, keyboard navigation, and screen reader (UIA) standards. See [`ACCESSIBILITY.md`](./ACCESSIBILITY.md) for full guidelines.

## Contributing

Contributions are welcome! Before opening an issue or pull request, please review:

- [`CONTRIBUTING.md`](./CONTRIBUTING.md) — fork workflow, branch naming (`<type>/<kebab-case-title>`), [Conventional Commits](https://www.conventionalcommits.org/), and NuGet package rules.
- [`CODE_OF_CONDUCT.md`](./CODE_OF_CONDUCT.md) — community expectations.
- [`ACCESSIBILITY.md`](./ACCESSIBILITY.md) — UI, i18n, and accessibility requirements.

## Security

To report security vulnerabilities or check supported versions, please refer to [`SECURITY.md`](./SECURITY.md).

## License and Liabilities

This is a local-running financial management application.<br />
Copyright &copy; 2026 Tayra Sakurai

This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.

You should have received a copy of the GNU General Public License along with this program. If not, see <https://www.gnu.org/licenses/>.
