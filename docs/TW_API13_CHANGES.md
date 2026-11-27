# Tilted Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/meoiswa/TiltedPlugin> (remote `origin`, default branch `main`).
- Base: `4f7e93edfd468f60da46d7a11190f521c56c8502` ("fix: Improve Conditions logic", committed 2025-08-17). No tag. At this commit `Tilted/Tilted.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0 and `Version` 4.3.0.1, and Dalamud assemblies referenced through `DalamudLibPath`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `0b2ff642f16e92dd47e8a85cb532ee4ee65ee89c` ("feat: Upgrade to API14, migrate to Dalamud.NET.Sdk", 2025-12-19), whose first parent is the base. It replaces `Microsoft.NET.Sdk` and `DalamudPackager` 13.0.0 with `Dalamud.NET.Sdk/14.0.1`.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

None. The branch is the upstream base unchanged.

## Build and package

Build command: Not recorded.

Last verified build: Not recorded.

Deployed copy (manifest file dated 2026-07-31):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.3.0.1.

## Runtime verification

Confirmed in game: Not recorded.

Pending: plugin load in the Taiwan client.

## Rebase policy

The base is the first parent of the API 14 transition `0b2ff64`, so no newer upstream `main` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps the project on `DalamudPackager` 13.0.0 and builds against Dalamud API 13. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
