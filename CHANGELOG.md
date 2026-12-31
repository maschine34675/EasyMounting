# Changelog

## [Unreleased]

## [3.0.0]

### Forge version notes
- Version for SPT 5.0. It does not run on older SPT versions; for SPT 4.1 use 2.0.1.
- Presets, settings and both config files are unchanged.
- Fixed: "Mount On Paper-Thin Railings" could also mount the weapon on a plain wall. It now needs a real top edge.
- Not tested on SPT 5.0 yet: co-op raids with Fika.

### Changed
- Ported to SPT 5.0 (EFT on IL2CPP). The SPT 4.1 build was removed.
- Reach tolerance: SPT 5.0 has no IL to rewrite, so the two transpilers are replaced there by patches that put the stand position on the player for the length of one check and restore it right after. Range, collision-checked final snap and live config are the same.
- Thin-rail synthesis: the 5.0 compiler copied `OnNothingFound` into its callers, so a patch on it would never run. On 5.0 the mod adds its own handler to the scan's "no point found" delegate instead.
- `DebugMountLogging` logs found points from `WeaponMountingComponent.OnFoundPoint`, so wall-lean points show up as well, and always before the validation result of the same point.
- The capture window of the support hotkey is a timestamp checked in `Update` instead of a coroutine.
- On SPT 5.0 the exit traces no longer name the calling method, because it is native code there. The support summary reads the game version from the exe.

### Fixed
- Thin-rail synthesis no longer accepts the topmost scan row as an edge. A wall that reaches above the scanned height was meant to be sorted out by the clearance ray, but that ray starts exactly on the wall's surface and can pass through it, as it did on SPT 5.0.

## [2.0.1]

### Forge version notes
- The F12 settings menu now shows readable names in a sensible order; your existing settings are kept.
- Fixed: on SPT 4.1, support packages were missing the server config and logs and wrongly reported no local server.
- The support hotkey no longer fires while you type in chat, and its privacy note now covers other players' chat and names in co-op.
- Fika co-op: the client plugin now only affects your own character; two patches also changed how teammates' mounts looked to you.

### Added
- Duck-typed `ConfigurationManagerAttributes` bag plus a `Tagged()` helper, so every setting carries a display name and an explicit order without referencing the ConfigurationManager assembly. Sections keep bind order (General, Cursed, Support, Debug); entries sort by descending `Order`. Config keys and section names are unchanged.
- `LocalPlayerCheck`, a shared own-player test using a cached Harmony field accessor (`MovementContext._player` is protected).
- Input-focus guard for the support hotkey, mirroring MoreQuickSlots' implementation but searching descendants, because Fika parks the selection on the chat panel root for a frame.

### Changed
- `WidenMountLayerMaskPatch` now hooks the `WeaponMountingComponent` constructor instead of the `MountingPointDetectionSystem` constructor it builds. Only the component carries the owning `MovementContext`, so the mask widening and its confirmation log can be limited to the local player; previously both ran once per remote human player.
- `SkipRotationOverlapPatch` and the three `MovementContext` debug traces are gated to the local player. `RotationOverlapPrediction` is public and non-virtual, so Fika's `ObservedMovementContext` inherited the bypass; Fika also drives `EnterMountedState`/`ExitMountedState` for observed players, which interleaved remote events - including a per-frame stack-trace capture on remote exits - into a trace meant for the local mount.
- Support-package privacy note extended in the zip readme, the archive comment and the README to cover co-op data (chat transcript with nicknames; on a host, the whole group's server logs).
- The hotkey's config description now steers toward a modifier combination, since the key is polled directly.
- README gained a co-op section recording the verified split: the server half feeds every connecting client and is safe to do so, the client half is local-only, with the two remaining cosmetic caveats named.

### Fixed
- Support package looked for the local server under the SPT 4.0 folder name, which does not exist on 4.1, so the server `config.json` and the SPT server logs were silently never collected while the summary reported "no local SPT server". Both call sites now probe `SPT_Runtime/` first and still accept the old `SPT/` layout.
- Documentation carried several 4.0-era claims into the 4.1 line: the requirements section still said SPT ~4.0.0, the fragility section still said the mod targets 4.0.13 and warned about auto-generated `GClassNNNN` names that 4.1 no longer uses, and the parameter reference still named the old scan classes.
- Removed a stale "verified against SPT 4.0.13" pin from the reach-tolerance transpiler comment and an unused import left over from the port.

## [2.0.0]

### Forge version notes
- Updated for SPT 4.1. This version requires SPT ~4.1.0; the 4.0 line stays on 1.2.0.
- The server half now belongs in `SPT_Runtime/user/mods/` - SPT 4.1 renamed the server folder. The client plugin still goes into `BepInEx/plugins/`.
- No gameplay changes compared to 1.2.0.

### Changed
- Server mod ported to net10.0 and the SPTarkov 4.1.0 packages; `ModMetadata` moved from `AbstractModMetadata` to `IModMetadata`.
- Client patches rebound from the 4.0 auto-generated `GClassNNNN` names to the real type names 4.1 exposes (`MountingPointDetectionSystem`, `WeaponMountingComponent`, `IdleWeaponMountingState`). This also removes the old hazard where a renumbered `GClass` name could silently resolve to a different class; a missing target now fails loudly.
- Deploy and reference paths made machine-independent and pointed at the renamed `SPT_Runtime` server folder.

## [1.2.0]

### Forge version notes
- New support-package hotkey (unbound by default - set one in the F12 menu under Support). One press collects the logs, both configs and a summary into a single zip, opens Explorer with it selected, and shows what it contains as the archive comment. If mount tracing is off, the first press turns it on and gives you time to reproduce the problem before packaging.
- The log now states on startup how many patches were applied, so a broken install is visible at a glance.
- A malformed server `config.json` no longer throws - the mod reports the parse error and falls back to defaults.

### Added
- Support-package generator: flushes BepInEx's disk log first (it otherwise only flushes on a 2 s timer and would drop the trace just reproduced), copies `LogOutput.log` with `FileShare.ReadWrite`, both configs and the two newest server logs (`*.log*`, so size-rotation archives count), and generates a summary with the loaded plugin list, the server-delivered `MountingSettings` and per-file notes. Writes the readme text into the zip's archive comment, cleans up older packages, and points at a file-sharing service for uploads.
- Per-patch registration with an applied/total startup summary, so one failing patch no longer takes down its whole group.

### Changed
- Server config parsing is wrapped in try/catch with a clear message; a missing `config.json` is now warned about instead of silently defaulting.
- Support hotkey ships unbound - a fixed default would likely collide with another mod, and the feature is niche.

## [1.1.0]

### Forge version notes
- EasyMounting is now a bundle: the familiar server mod plus an optional client plugin that unlocks what no server setting can reach. Thin railings that the game could never detect as a surface become mountable, tight spots no longer pull you in and eject you again, and horizontal aim stops locking up at cramped mounting spots.
- Also fixes a vanilla weapon-data bug: weapons like the TRG M10 used to float a metre beside your body with stretched arms while mounted.
- Every client tweak, including the more aggressive "Cursed" options, can be switched off individually in the F12 menu.

### Added
- Client plugin, shipped as `maschine-EasyMounting.Client.dll` and sharing the GUID `com.maschine.EasyMounting` with the server half, with: detection layer-mask widening for LowPoly-only railings, a bypass for the body-clearance check, a transpiler for the reach tolerance plus a collision-checked final snap, mount-point synthesis for paper-thin colliders, a rotation-overlap bypass, weapon rig-anchor normalization, and opt-in mount tracing.

### Changed
- `AnySurface` clearance ray corrected from 0.5 to 0.15: that value doubles as the length of the forward clearance ray that discards a found edge, so the maximum-leniency preset was stricter than vanilla near obstructions.
- An unknown preset name now leaves the database untouched instead of force-applying `Vanilla` over values other mods may have set.
- Config lookup uses the real `Config` folder casing, so it also works on case-sensitive filesystems.

## [1.0.0]

### Forge version notes
- Initial release: a server mod that makes bipod deployment and weapon mounting far less picky about the surface, via four presets from `Vanilla` to `AnySurface`, and widens how far up and down you can look while mounted.

### Added
- Preset system over `MountingSettings.PointDetectionSettings` and the pitch limits in `MountingSettings.MovementSettings`, applied at server startup, with optional per-field overrides layered on top of the chosen preset.
