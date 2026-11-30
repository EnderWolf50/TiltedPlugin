# Tilted Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/meoiswa/TiltedPlugin> (remote `upstream`, default branch `main`). The fork is remote `origin`.
- Base: `4f7e93edfd468f60da46d7a11190f521c56c8502` ("fix: Improve Conditions logic", committed 2025-08-17). No tag. At this commit `Tilted/Tilted.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0 and `Version` 4.3.0.1, and Dalamud assemblies referenced through `DalamudLibPath`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `0b2ff642f16e92dd47e8a85cb532ee4ee65ee89c` ("feat: Upgrade to API14, migrate to Dalamud.NET.Sdk", 2025-12-19), whose first parent is the base. It replaces `Microsoft.NET.Sdk` and `DalamudPackager` 13.0.0 with `Dalamud.NET.Sdk/14.0.1`.
- Other remotes compared: none.
- Local commits on `api13`: this record and `AGENTS.md` only (`960d391`, `67c4a15`).

## Changes

- Added a Traditional Chinese (Taiwan) interface for the settings, debug options and command help in `Tilted/TiltedUI.cs` and `Tilted/TiltedPlugin.cs`. `Tilted/Loc.cs` loads the 39-entry `Tilted/Localization/zh-TW.json` catalog embedded by `Tilted/Tilted.csproj` when Dalamud language is `tw` and uses English otherwise. The audit is in `docs/zh-TW-inventory.tsv`. The punchline and description are translated directly in `Tilted/Tilted.json`.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore Tilted/Tilted.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Tilted/Tilted.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `960d3918e`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.3.0.1.
- Package: `Tilted/bin/Release/Tilted/latest.zip`.
- `latest.zip` SHA-256: `c10ccabb760502763c1a48fa192e2c29e3893e8394b2ed17f6d2c9324f5400f4`.

Earlier deployed copy (manifest file dated 2026-07-31; not redeployed on 2026-11-27):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.3.0.1.

## Runtime verification

Confirmed in game: Not recorded.

Pending in the Taiwan client:

- Load the plugin.
- Set the Dalamud language to `tw`, open `/tilted` and check the settings, debug options and command help in Traditional Chinese. Switch Dalamud to English and check that those strings display in English.

## Rebase policy

The base is the first parent of the API 14 transition `0b2ff64`, so no newer upstream `main` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps the project on `DalamudPackager` 13.0.0 and builds against Dalamud API 13. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
