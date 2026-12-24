# HALA MANOPOLY

**Studio:** ASHURIAN STUDIO  
**Engine:** Unity 6.7 LTS (6000.7.0f1)  
**Language:** C#  
**Target:** Android ARM64, Portrait  
**Render pipeline:** Universal Render Pipeline (URP)

This repository starts the clean Unity foundation for HALA MANOPOLY. It is intentionally limited to Phase 1: project foundation, platform settings baseline, brand tokens, folder structure, and cloud-build preparation.

## Current phase

### Phase 1 — Project Foundation
- Unity 6.7 LTS project baseline.
- URP package dependency.
- Android ARM64 / portrait target baseline documented.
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
In Unity, switch the active platform to Android, set:
- Scripting backend: IL2CPP
- Target architectures: ARM64
- Orientation: Portrait
- Minimum Android API: choose after device-support policy is approved
- Graphics API: Vulkan with OpenGLES3 fallback, subject to device testing

Do not publish an APK until Android Build Support (SDK, NDK, OpenJDK) is installed in the build environment and a real build has completed.

## Brand
Deep charcoal, smoky black, muted premium orange, metallic gold, warm white, and dark bronze. Blue, green, and purple are not primary brand colors. Arabic UI uses Cairo and RTL; font files must be added only from a properly licensed source.

## Cloud build
Unity Build Automation is connected to this repository's `main` branch. Configure an Android build target in the Unity Dashboard after confirming the project imports and the required Android modules are available.

## Quality gate
A phase is not complete until its project imports, compiles, runs the defined checks, and is documented. No placeholder feature may be described as production-ready.
