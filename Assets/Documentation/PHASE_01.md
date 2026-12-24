# Phase 1 — Project Foundation

## Baseline
- Editor: Unity 6.7 LTS, 6000.7.0f1.
- Render pipeline package: URP 17.7.0.
- Targets: Android ARM64 and iOS ARM64.
- Orientation: Portrait.
- Scripting: C#.
- Shared Unity project and shared game code for both platforms.

## Folder layout
- `Assets/Scenes` — Unity scenes.
- `Assets/Scripts/Foundation` — shared project foundation and brand tokens.
- `Assets/Art` — approved art assets.
- `Assets/Audio` — approved audio assets.
- `Assets/Fonts` — licensed font files (Cairo to be added after license/source verification).
- `Assets/Prefabs` — reusable prefabs.
- `Assets/Settings` — render and project settings assets.
- `Assets/Documentation` — project decisions and implementation notes.
- `Assets/Editor` — Editor-only setup utilities.

## Brand rules
Use deep charcoal, smoky black, muted premium orange, metallic gold, warm white, and dark bronze. Do not use blue, green, or purple as primary brand colors. Arabic UI must support RTL. Cairo is the selected Arabic typeface; no font binary has been bundled yet because its exact licensed source has not been approved.

## Android build profile
Configure a dedicated Android target in Unity Build Automation:
- Scripting backend: IL2CPP.
- Architecture: ARM64 only.
- Orientation: Portrait.
- Output: APK for direct testing; AAB for Google Play.
- Release signing: secure keystore in Build Automation credentials, never in Git.
- Minimum/target API and graphics API order: confirm against release requirements and device testing.

## iOS build profile
Configure a separate iOS target in Unity Build Automation:
- Scripting backend: IL2CPP.
- Architecture: ARM64.
- Orientation: Portrait.
- Output: signed IPA for supported testing/distribution workflows.
- Final Bundle Identifier must be selected before signing.
- Development or Distribution certificate in .p12 format and matching provisioning profile must be stored in Build Automation credentials, never in Git.
- For ad-hoc device installation, the device UDID must be included in the development/ad-hoc provisioning profile.

Unity Build Automation can build iOS without the user owning a Mac. Local iOS builds require macOS and Xcode. Apple signing assets are required to install a development build on a device or distribute the app. App Store distribution and services such as Game Center or In-App Purchases require Apple Developer Program membership. Keep all signing secrets outside the repository.

## URP configuration gate
URP 17.7.0 is declared as a project dependency. The Editor bootstrap script at `Assets/Editor/UrpProjectBootstrap.cs` creates the mobile renderer and URP pipeline assets in `Assets/Settings` and assigns the default render pipeline when the project is imported in Unity Editor. This script has not yet been executed in a verified Unity Editor session. Confirm the generated assets and successful import in Unity Build Automation before marking URP verified.

## Verification status
- Repository source connection: configured in Unity Build Automation (user-confirmed screenshot).
- Unity project scaffold: committed to `main`.
- Unity Editor import: not yet verified by a completed cloud build.
- Android build: not yet run.
- iOS build: not yet run.
- APK / AAB / IPA: not produced.
