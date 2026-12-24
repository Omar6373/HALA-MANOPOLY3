# HALA MANOPOLY

**Studio:** ASHURIAN STUDIO  
**Engine:** Unity 6.7 LTS (6000.7.0f1)  
**Language:** C#  
**Targets:** Android ARM64 and iOS  
**Orientation:** Portrait  
**Render pipeline:** Universal Render Pipeline (URP)

This repository starts the clean Unity foundation for HALA MANOPOLY. The project is intended to share one codebase and game experience across Android and iOS.

## Current phase

### Phase 1 — Project Foundation
- Unity 6.7 LTS project baseline.
- URP package dependency and Editor bootstrap for mobile pipeline assets.
- Android ARM64 and iOS target requirements documented.
- Foundation folder structure.
- Brand color tokens in C#.
- Initial boot scene and build-scene registration.
- Unity Build Automation source control connection preparation.

### Explicitly not implemented yet
- Game screens and navigation.
- Manopoly, Domino, Chess, or Table gameplay.
- Backend, accounts, voice rooms, matchmaking, economy, or multiplayer.
- Real purchases, currency transactions, or production services.

## Open the project
Open this repository with **Unity 6000.7.0f1**. Allow Unity to resolve packages and import assets.

## Android build target
Configure a separate Android target in Unity Build Automation:
- Scripting backend: IL2CPP
- Target architectures: ARM64
- Orientation: Portrait
- Minimum/target Android API: confirm against release requirements before release
- Graphics API: Vulkan with OpenGLES3 fallback, subject to device testing
- Signing: use a secure keystore stored in Build Automation credentials; never commit it

Expected outputs: APK for direct testing and AAB for Google Play distribution.

## iOS build target
Configure a separate iOS target in Unity Build Automation:
- Platform: iOS
- Scripting backend: IL2CPP
- Architecture: ARM64
- Orientation: Portrait
- Bundle Identifier: choose and register the final reverse-DNS identifier before signing
- Signing: Apple Development or Apple Distribution certificate (.p12) and matching provisioning profile, stored securely in Build Automation credentials
- Test device UDID must be registered in the provisioning profile for ad-hoc development installation

Unity Build Automation can build iOS without the user owning a Mac. Local iOS builds require macOS and Xcode. Device testing and App Store distribution require the appropriate Apple signing setup; App Store distribution, Game Center, and In-App Purchases require Apple Developer Program membership. Do not commit certificates, private keys, provisioning profiles, passwords, or App Store Connect API keys to this repository.

Expected output: signed IPA for supported testing/distribution workflows. An unsigned Xcode project or unsigned IPA is not a ready-to-install iPhone app.

## Brand
Deep charcoal, smoky black, muted premium orange, metallic gold, warm white, and dark bronze. Blue, green, and purple are not primary brand colors. Arabic UI uses Cairo and RTL; font files must be added only from a properly licensed source.

## Cloud build
Unity Build Automation is connected to this repository's `main` branch. Create **two independent build targets**: Android and iOS. Do not assume that configuring one target automatically configures the other.

## Quality gate
A phase is not complete until its project imports, compiles, runs the defined checks, and is documented. No placeholder feature may be described as production-ready. Android and iOS must each pass a successful cloud build before the platform is marked verified.
