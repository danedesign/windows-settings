# Agent Instructions

This project is a native WPF replacement for Windows Settings, aimed at Windows Server Core used as a lightweight workstation. Keep the app independent from UWP Settings and Control Panel wherever practical.

## Working Rules

- Use C# WPF and the existing project structure. Do not add NuGet packages unless the user explicitly approves the dependency.
- Prefer Windows built-in APIs, registry keys, services, COM, PowerShell cmdlets, DISM, netsh, wevtutil, manage-bde, reagentc, slmgr, auditpol, and similar inbox tools.
- Keep changes scoped to the requested setting area. Do not refactor unrelated pages while adding a feature.
- For write operations that can disrupt the machine, use a confirmation dialog and describe restart/admin requirements in the page text.
- Do not reintroduce `ms-settings:` launches as the real implementation. A page may show service/status fallbacks, but it should stay inside this app.
- Preserve user changes. Do not revert unrelated files or generated work.

## Required Documentation Updates

Every functional update must update documentation in the same change set.

- Update `README.md` when a page, setting, route, capability, or limitation changes.
- Update `CHECKPOINTS.md` after each development batch:
  - mark completed checkpoints,
  - add newly discovered blockers,
  - update the current percentage estimate when it materially changes,
  - add the next recommended checkpoint.
- If a new Server Core page is added, document it under the system maintenance list in `README.md` and add it to `CHECKPOINTS.md`.
- If a new Windows Settings page gains real write support, update the matching bullet in `README.md`.
- If verification is blocked, record the exact blocker in `CHECKPOINTS.md`.

## Implementation Checklist

For each new setting page:

1. Add the route in `RenderNativeSettingsPage`.
2. Add the page to `SupportsNativePage`.
3. Add or update the visible category entry in `BuildCategories`.
4. Add native read/write methods in `NativeSettings.cs`.
5. Add confirmation dialogs for risky operations.
6. Update `README.md`.
7. Update `CHECKPOINTS.md`.
8. Run static checks for symbols/routes and C# brace balance.
9. Attempt a build with:

```powershell
.\.dotnet\dotnet.exe build .\WindowsSettingsClone.csproj
```

## Current Known Build Blocker

The current desktop sandbox repeatedly fails before C# compilation because MSBuild cannot delete:

```text
obj\Debug\net8.0-windows\WindowsSettingsClone_MarkupCompile.cache
```

This is a WPF intermediate-cache permission issue. Keep reporting it separately from real C# compile errors. When the user fixes or deletes that cache locally, rerun the build and address any actual compiler errors.
