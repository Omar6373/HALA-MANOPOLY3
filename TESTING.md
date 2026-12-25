# HALA MANOPOLY — First Test Pass

## Project baseline
- Unity Editor: **6000.7.0f1** (see `ProjectSettings/ProjectVersion.txt`).
- Target: Android ARM64, portrait.
- Repository: `Omar6373/HALA-MANOPOLY3`.

## Run the room rule smoke tests
1. Open the repository in Unity Editor **6000.7.0f1**.
2. Wait for package resolution and script compilation to finish.
3. Open the Unity Console and clear previous messages.
4. Select **HALA > Run Room Smoke Tests** from the top menu.
5. Confirm the Console prints: `[HALA TESTS] PASS — 9 smoke-test groups completed.`
6. If a test fails, copy the complete first `[HALA TESTS] FAIL` message and stack trace.

The smoke tests cover room capacity thresholds, microphone-seat unlock level, room creation validation, password requirement for private rooms, tag/rules length limits, tab indices, and Arabic/Sorani labels.

## Android device test
1. In Unity, open **File > Build Profiles** (or **Build Settings** if using the legacy interface).
2. Select Android and switch platform if needed.
3. Set scripting backend to IL2CPP and target architecture to ARM64.
4. Set orientation to Portrait.
5. Build an APK and install it on an Android device.
6. Verify:
   - App opens in portrait and the lobby is visible.
   - The four approved game entries are shown; no Ludo entry exists.
   - The curved game carousel responds to touch drag and selection.
   - The Rooms tab opens and reports that account/backend services are unavailable rather than showing fabricated rooms.
   - Guest entry is explicitly temporary; it does not claim server authentication.
   - The account, social, and room services do not report successful operations without a configured server.

## Current test boundary
This repository currently contains unavailable/fail-closed adapters for authentication, social, and room services. Therefore live registration, room creation, room discovery, voice chat, moderation, and multiplayer cannot pass end-to-end tests until a real backend and credentials are configured.

A successful Editor smoke-test run or local APK build has **not** been recorded by this commit. Record the Unity Console result and build outcome after running these steps. Never commit keystores, passwords, access tokens, certificates, or production secrets.
