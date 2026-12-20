# AGENTS.md

## Project & Layout
- Stack: C#, .NET 11, Windows App SDK, WinUI.
- App project directory: `MenMen/MenMen.csproj`
- Localization resources: `MenMen/Strings/ja-JP/*.resw`
- Do not manually edit `bin/`, `obj/`, or compiler-generated XAML/C# files.

## Commands
- Restore: `dotnet restore MenMen.slnx>`
- Build: `dotnet build MenMen -c Debug -p:Platform=x64`
- Format check: `dotnet format MenMen.slnx --verify-no-changes`

## WinUI & XAML Guidelines
- Prefer native WinUI controls and built-in `ThemeResource` styling; preserve light, dark, and high-contrast support.
- Put user-facing strings in `.resw` files and wire them via `x:Uid` rather than hardcoding literals.
- Keep `x:Bind` paths strongly typed and verify inherited properties on derived model classes.
- Keep UI thread work light; use `async`/`await` and `DispatcherQueue` safely when updating UI state.
- Please refer to the [Microsoft Learn's offcial documents](https://learn.microsoft.com/ja-jp/windows/windows-app-sdk/api/winrt/) for information about Windows App SDK and WinUI.
- Please check out the [.NET 11 reference](https://learn.microsoft.com/ja-jp/dotnet/) for information and updates about .NET 11.

## Code & Repo Conventions
- Follow existing MVVM / service / data-access boundaries; keep changes focused on the task.
- Respect the repository license and do not alter license headers unless asked.
- Update English documentation when behavior or setup steps change.

## Git & Pull Requests
- Create branches using `<type>/<kebab-case-title>`.
- Make commits with following [Conventional Commits](https://www.conventionalcommits.org/).
- Link every PR to an existing, non-duplicate Issue or Discussion (`Closes #<id>` or context link).
- Post brief progress updates during longer tasks and summarize verification commands run.