# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABLoggerManager.csproj.
4. Upgrade ABLoggerSer.csproj.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name              | Current Version | New Version  | Description                         |
|:--------------------------|:---------------:|:------------:|:------------------------------------|
| DG.AdvancedDataGridView   | 1.1.25411.9     | 1.2.32219.20 | Recommended for .NET 8 compatibility; matches the reference project |

### Project upgrade details

This section contains details about each project upgrade and modifications that need to be done in the project.

#### ABLoggerManager modifications

Project properties changes:
- Retain `net472;netcoreapp3.1;net8.0-windows`. This WinForms manager requires the Windows-specific .NET 8 target; the reference manager uses the same target framework pattern. Do not append a duplicate `net8.0-windows` target.

NuGet packages changes:
- Update `DG.AdvancedDataGridView` from `1.1.25411.9` to `1.2.32219.20` to address the analyzer's compatibility finding and match the reference project's package version.

Other changes:
- Keep the Windows Forms framework configuration associated with the Windows-specific target.

#### ABLoggerSer modifications

Project properties changes:
- Retain `net472;netcoreapp3.1;net8.0`, matching the requested target frameworks and the reference service project. Do not add a Windows-specific target to this non-WinForms service project.

Other changes:
- Verify target-specific service dependencies and existing conditional framework references remain intact for all three target frameworks.
