# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABUsersPassSer/ABUsersPassSer.csproj.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded. The analyzer recommends adding `net8.0-windows`; this target is omitted because the requested final target frameworks are exactly `net472;netcoreapp3.1;net8.0`.

### Project upgrade details

#### ABUsersPassSer/ABUsersPassSer.csproj modifications

Project properties changes:
- Keep target frameworks as `net472;netcoreapp3.1;net8.0`, as explicitly requested. These already match the analyzer's reported current target frameworks.
- Do not add `net8.0-windows`, which was recommended by analysis but is outside the requested target framework list.

NuGet packages changes:
- None reported by analysis.

Feature upgrades:
- None reported by analysis.

Other changes:
- Use `ABSettingsSer` as the reference for project style and package version conventions while verifying the project's current configuration.