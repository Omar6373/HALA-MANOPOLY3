# Phase 1 — Project Foundation

## Baseline
- Editor: Unity 6.7 LTS, 6000.7.0f1.
- Render pipeline package: URP 17.7.0.
- Target: Android ARM64, portrait.
- Scripting: C#.

## Folder layout
- `Assets/Scenes` — Unity scenes.
- `Assets/Scripts/Foundation` — shared project foundation and brand tokens.
- `Assets/Art` — approved art assets (currently empty).
- `Assets/Audio` — approved audio assets (currently empty).
- `Assets/Fonts` — licensed font files (Cairo to be added after license/source verification).
- `Assets/Prefabs` — reusable prefabs.
- `Assets/Settings` — render and project settings assets.
- `Assets/Documentation` — project decisions and implementation notes.

## Brand rules
Use deep charcoal, smoky black, muted premium orange, metallic gold, warm white, and dark bronze. Do not use blue, green, or purple as primary brand colors. Arabic UI must support RTL. Cairo is the selected Arabic typeface; no font binary has been bundled yet because its exact licensed source has not been approved.

## Android build profile checklist
The cloud build target must be configured for:
- Platform: Android.
- Scripting backend: IL2CPP.
- Architecture: ARM64 only.
- Orientation: Portrait.
- Development Build: off for release builds.
- Keystore: managed securely by Unity Build Automation; never commit signing keys or passwords.

Minimum Android API, target API, graphics API order, package identifier, application version, and signing mode remain release decisions and must be confirmed before a distributable release build.

## URP configuration gate
URP 17.7.0 is declared as a project dependency. The active URP Pipeline Asset and Universal Renderer Asset must be generated/assigned in Unity 6.7 Editor and then committed. Merely installing the package does not activate URP. Do not mark the render pipeline fully configured until the assets are assigned and a cloud import/build verifies them.

## Verification status
- Repository source connection: configured in Unity Build Automation (user-confirmed screenshot).
- Unity project scaffold: committed to `main`.
- Unity Editor import: not yet run in this environment.
- Android build: not yet run.
- APK: not produced.
