# HALA MANOPOLY — Native Android Foundation

ASHURIAN STUDIO

This branch is a clean Android-native C++ foundation. It does not modify the existing Unity project on `main`.

## Phase 1
- Android ARM64 shell using Android NDK, CMake, NativeActivity and OpenGL ES 3.
- Portrait orientation and approved charcoal / muted orange / metallic gold identity.
- C++17 application core separated from Android lifecycle and rendering.
- Automated debug APK build.
- Architecture prepared for later Nakama backend and LiveKit voice integration.

## Status
This is a foundation, not a completed social game. Accounts, production voice rooms, matchmaking, economy, moderation and complete gameplay for Manopoly, Domino, Chess and Table are not yet implemented. No server is deployed and no paid service is enabled.

## Build
Use Android Studio with Android SDK Platform 35 and NDK 27.2.12479018. Run `assembleDebug`. The workflow in `.github/workflows/android-apk.yml` builds a debug APK on pushes to this branch.

## Technical direction
- C++17 core; Android NDK + CMake
- NativeActivity + OpenGL ES 3
- ARM64 (arm64-v8a), portrait
- Backend candidates: Nakama (self-hosted) and LiveKit (self-hosted voice). Hosting remains unprovisioned until a free viable region and capacity are verified.

## Quality gate
A drawn screen is not a completed feature. Production features require server authority, error handling, device testing and integration tests. A debug APK is for testing only and is not a release-signed APK.
