# Purirun

Purirun is the core data-access, MVVM, and machine-learning class library that powers [MenMen](https://github.com/Tayra-Sakurai/MenMen), a local-first personal finance application built with .NET 11, Windows App SDK, and WinUI.

This README is also packed as the NuGet package README for `Purirun` (`1.0.0-beta.6`).

## Table of Contents

- [Features](#features)
- [Requirements](#requirements)
- [Getting Started](#getting-started)
  - [Dependency Injection Setup](#dependency-injection-setup)
  - [Database Migrations](#database-migrations)
- [Configuration](#configuration)
  - [Paths and Environment Variables](#paths-and-environment-variables)
  - [ML Files](#ml-files)
- [Namespaces Overview](#namespaces-overview)
- [Building](#building)
- [License](#license)

## Features

- **SQLite Persistence with EF Core**: `PurirunContext` manages `Categories` (including `Budget` and hierarchical parent/child links), `FinancialStatuses`, and `Items` with automatic `float[]` ↔ `byte[]` embedding vector conversion (`VectorConverter`), global soft-delete query filters (`!IsDeleted`), and logical deletion in `SaveChanges` / `SaveChangesAsync`.
- **MVVM ViewModels & Messaging**: Ready-to-use `CommunityToolkit.Mvvm` ViewModels for weekly cash-flow aggregation (`HomeViewModel`), listing, filtering, creating, editing, validating, and deleting categories (including `Budget` validation against child category totals and recursive `TotalAmount` loading over the past month), financial statuses (payment methods), and transaction items, coordinated through strongly-typed `WeakReferenceMessenger` messages.
- **Validation Attributes**: Custom `DataAnnotations` attributes (`DatePastAttribute`, `TimePastAttribute`) ensuring combined date/time entries are in the past.
- **Embedding & ONNX ML Integration**:
  - `PurirunDataEntryService` (`IDataEntryService`) generates text embeddings via `Microsoft.Extensions.AI` (`IEmbeddingGenerator<string, Embedding<float>>`), appends labeled vectors to `data.jsonl`, and updates category metadata in `config.json`.
  - `PurirunMachineLearningService` (`IMachineLearningService<int, Item>`) scores item embeddings through an ML.NET `PredictionEnginePool<OnnxInput, OnnxOutput>` loaded from an ONNX model via `OnnxModelLoader` and `FromOnnxFile`. `ItemViewModel.Suggest()` reorders predicted categories first and appends any remaining categories so none are dropped.

## Requirements

- **OS**: Windows 11 (`TargetPlatformMinVersion`: `10.0.22000.0`)
- **.NET / SDK**: `net11.0-windows10.0.26100.0` with Windows App SDK (`Microsoft.WindowsAppSDK` `2.7.1-experimental`)
- **Embedding Generator**: An `IEmbeddingGenerator<string, Embedding<float>>` implementation producing **128-dimensional** float vectors (MenMen uses [Ollama](https://ollama.com/) via `OllamaSharp` with `qwen3-embedding:8b`)
- **ONNX Model (optional)**: A classification model at `PathsConfig.OnnxFilePath` accepting input column `"input"` (`float[128]`) and producing output column `"output"` (float logits, default length `10` in `OnnxOutput`)

### Key Dependencies

- `CommunityToolkit.Mvvm` (`8.4.2`)
- `Microsoft.EntityFrameworkCore` / `Sqlite` / `Relational` / `Design` / `Tools` (`11.0.1`)
- `Microsoft.Extensions.AI` (`11.1.0`)
- `Microsoft.Extensions.DependencyInjection` (`11.0.1`)
- `Microsoft.Extensions.ML` (`6.0.0`)
- `Microsoft.ML` / `Microsoft.ML.OnnxTransformer` (`6.0.0`)
- `Microsoft.ML.OnnxRuntime` (`1.32.0`)
- `Microsoft.WindowsAppSDK` (`2.7.1-experimental`)
- `Microsoft.Windows.SDK.BuildTools` (`10.0.28000.3231`)

## Getting Started

### Dependency Injection Setup

Register `PurirunContext`, an embedding generator, the data-entry service, optional ONNX inference services, and ViewModels in your `IServiceCollection`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;
using Purirun.Configs;
using Purirun.Contexts;
using Purirun.Extensions;
using Purirun.ML;
using Purirun.Models;
using Purirun.ViewModels;

ServiceCollection services = new();

// Register an IEmbeddingGenerator<string, Embedding<float>> configured for 128 dimensions.
// Example using OllamaSharp:
// services.AddEmbeddingGenerator(
//     new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3-embedding:8b"))
//     .ConfigureOptions(options => options.Dimensions = 128);

services.AddDbContextFactory<PurirunContext>(options =>
    options.UseSqlite("Data Source=Purirun.sqlite3"));

// Optional: enable ONNX-based category suggestions when model.onnx is present.
// Note the parameter order: outputColumnNames first, then inputColumnNames.
if (File.Exists(PathsConfig.OnnxFilePath))
{
    services.AddPredictionEnginePool<OnnxInput, OnnxOutput>()
        .FromOnnxFile(
            filePath: PathsConfig.OnnxFilePath,
            outputColumnNames: ["output"],
            inputColumnNames: ["input"]);
    services.AddSingleton<IMachineLearningService<int, Item>, PurirunMachineLearningService>();
}

services.AddSingleton<IDataEntryService, PurirunDataEntryService>();

services.AddTransient<HomeViewModel>();
services.AddTransient<CategoriesViewModel>();
services.AddTransient<CategoryViewModel>();
services.AddTransient<FinancialStatusesViewModel>();
services.AddTransient<FinancialStatusViewModel>();
services.AddTransient<ItemsViewModel>();
services.AddTransient<ItemViewModel>();
```

Before using `PurirunDataEntryService` or `PurirunMachineLearningService`, ensure the directories referenced by `PathsConfig` exist:

```csharp
foreach (string folder in new[] { PathsConfig.ConfigPath, PathsConfig.DataPath, PathsConfig.OnnxPath })
{
    Directory.CreateDirectory(folder);
}
```

### Database Migrations

Apply migrations at startup using the registered `IDbContextFactory<PurirunContext>`:

```csharp
using PurirunContext context = serviceProvider
    .GetRequiredService<IDbContextFactory<PurirunContext>>()
    .CreateDbContext();

context.Database.Migrate();
```

`FakePurirunContextFactory` implements `IDesignTimeDbContextFactory<PurirunContext>` (targeting `Data Source=Database.sqlite3`) for running EF Core CLI tooling directly against this project:

```powershell
dotnet ef migrations add <MigrationName> --project Purirun/Purirun.csproj
```

## Configuration

### Paths and Environment Variables

`Purirun.Configs.PathsConfig` resolves file locations using the following environment variables, falling back to `MyDocuments\MenMen`:

| Property | Environment Variable | Default Value |
| --- | --- | --- |
| `ConfigPath` | `MEN_MEN_CONFIG_DATA_PATH` | `%USERPROFILE%\Documents\MenMen` |
| `ConfigFilePath` | — | `<ConfigPath>\config.json` |
| `DefaultDataPath` | — | `<ConfigPath>\data` |
| `DefaultOnnxPath` | — | `<ConfigPath>\onnx` |
| `DataPath` | `MEN_MEN_DATA_PATH` | `DefaultDataPath` |
| `OnnxPath` | `MEN_MEN_ONNX_PATH` | `DefaultOnnxPath` |
| `DataFilePath` | — | `<DataPath>\data.jsonl` |
| `OnnxFilePath` | — | `<OnnxPath>\model.onnx` |

### ML Files

- **`config.json`** (`PurirunConfig`): JSON object storing category class IDs and count:
  ```json
  {
    "Classes": [1, 2, 3],
    "NumCategories": 3
  }
  ```
- **`data.jsonl`** (`ItemCategory`): Newline-delimited JSON records appended when items are saved, each containing a `Category` ID (`int`) and an `Item` embedding (`float[128]`).
- **`model.onnx`**: ONNX model loaded by `OnnxModelLoader` using `ApplyOnnxModel` with input column `"input"` (`OnnxInput.Vector`) and output column `"output"` (`OnnxOutput.Logit`).

## Namespaces Overview

| Namespace | Contents |
| --- | --- |
| `Purirun.Configs` | `PathsConfig`, `PurirunConfig` |
| `Purirun.Contexts` | `PurirunContext` (EF Core `DbContext` with soft deletes and vector conversion) |
| `Purirun.Converters` | `VectorConverter` (`float[]` ↔ `byte[]` EF Core value converter) |
| `Purirun.DataAnnotations` | `DatePastAttribute`, `TimePastAttribute` |
| `Purirun.Expressions` | `ExpressionExtractor` (expression-based property lookup and assignment) |
| `Purirun.Extensions` | `PredictionEnginePoolBuilderExtensions.FromOnnxFile` |
| `Purirun.Fakes` | `FakePurirunContextFactory` (design-time EF Core factory) |
| `Purirun.Messages` | `CategoryInvokedMessage`, `CategoryUpdatedMessage`, `FinancialStatusInvokedMessage`, `FinancialStatusRemovedMessage`, `FinancialStatusUpdatedMessage`, `IsExpenseChangedMessage`, `ItemInvokedMessage`, `ItemUpdatedMessage` |
| `Purirun.ML` | `IDataEntryService`, `PurirunDataEntryService`, `IMachineLearningService<TKey, TData>`, `PurirunMachineLearningService`, `OnnxModelLoader` |
| `Purirun.Models` | `ModelBase`, `Category`, `FinancialStatus`, `Item`, `ItemCategory`, `OnnxInput`, `OnnxOutput` |
| `Purirun.ViewModels` | `HomeViewModel`, `CategoriesViewModel`, `CategoryViewModel`, `FinancialStatusesViewModel`, `FinancialStatusViewModel`, `ItemsViewModel`, `ItemViewModel` |

## Building

From the repository root:

```powershell
dotnet restore MenMen.slnx
dotnet build Purirun/Purirun.csproj -c Debug
```

To pack the NuGet package (including this `README.md`):

```powershell
dotnet pack Purirun/Purirun.csproj -c Release
```

## License

Copyright &copy; 2026 Tayra Sakurai

This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.

You should have received a copy of the GNU General Public License along with this program. If not, see <https://www.gnu.org/licenses/>.

