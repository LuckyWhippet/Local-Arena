# Upstream Policy

## Base

- Project: `ed0ard/CS2-Bot-Improver`
- Packaged runtime base: `v1.4.10`
- Synced upstream source version: `1.4.10`
- Synced upstream commit: `bbbad35fb7e86988aee11149ed749dc47ce3ebaa`
- Vendored snapshot tag: `vendor-sync-2026-11-28`
- Plus release line: `1.8.0`

The repository stores source and configuration deltas. Upstream publishes a full Windows archive per release,
so the package script expands that archive for the runtime layout and overlays the vendored sources, the
BotHider identity data, the pinned engine-compatible runtimes, and the current Plus builds instead of
committing generated or third-party binaries.

## Pinned Runtime Inputs

The machine-readable source of truth is `scripts/dependencies.json`.

- `CS2BotImprover.zip` (upstream `v1.4.10`) supplies the official Windows runtime layout.
- MetaMod 2.0.0-git1406 supplies the engine 26 loader.
- CounterStrikeSharp v1.0.381 with its bundled .NET runtime replaces the stale upstream copy.
- RayTrace v1.0.16 supplies both the native module and the CounterStrikeSharp API/implementation.
- BotHider `v0.7.2`, BotController `v0.9.2`, and BotVision `v0.4.0` supply the native modules;
  the BotHider archive also carries the C# side, which the fork rebuilds from its pinned commit.
- BotAI reads its signatures and offsets from `gamedata.json` since upstream `v1.4.10`; the file ships
  next to the plugin DLL.
- BotAI, BotAimImprover, BotBuy, BotRandomizer, BotState, and NadeSystem are rebuilt from the pinned source tree
  so release DLLs never replace post-release fixes.
- NadeSystem receives `RayTraceApi.dll` from the verified v1.0.16 archive through an explicit MSBuild property;
  clean builds do not depend on an ignored `libs` file left on the developer machine. BotAimImprover traces
  through the CounterStrikeSharp `Trace` helper instead, so line of sight keeps working even when the
  RayTrace native module cannot expose its meta interface.
- Plus-built `BotHiderImpl`, `BotHiderApi`, `BotControllerImpl`, and `BotControllerApi` assemblies overlay
  their upstream locations.
- The Plus Panel replaces the upstream Panel executable while retaining the same standalone workflow.

Every downloaded archive and each critical runtime DLL is SHA-256 verified before packaging.

## Synchronizing

1. Fetch `upstream/main` and inspect release notes, issues, and relevant PRs.
2. Rebase or merge in an isolated branch.
3. Preserve Plus-only modules and Panel routes.
4. Reconcile I18N by keeping the entire new upstream key/dictionary set, then reapply Plus keys and translations.
5. Refresh catalogs only from a traceable source and verify locale and entry counts.
6. Build all three targets and create a disposable package before updating the pinned manifest.

## Third-Party Data

Weapon images and localized skin names are derived from `Nereziel/cs2-WeaponPaints`. Indonesian currently uses the
English fallback because that source does not provide an Indonesian skin-name table. This fallback affects display
only; item application uses numeric catalog identifiers.

BotHider is maintained at `XBribo/CS2-Bot-Hider`. The package tracks v0.3.0, which supplies the current Windows
identity synchronization, team-join scope, entity-packing protection, and gamedata-driven
`CServerSideClient::SetName` target. Packaging verifies the official release archive and native DLL hashes without
binary patching.

`BotHiderImpl` supplements native name publication only for slots reported by BotHider as managed bots, through
`CBasePlayerController.m_iszPlayerName`, and forces the Plus `bot_info.json` name source before bots are created. It
does not write names for human-player slots. Steam IDs, avatars, cards,
crosshair codes, ping, scoreboard flair, bot disguise, respawn behavior, and every upstream enhanced-bot module stay
on their existing paths. The repository can verify this isolation and the package layout automatically, but the final
host-local scoreboard result still requires an in-game Enhanced Bots practice match.
