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

## Cloud APK build (no local PC required)
The repository now includes a GitHub Actions workflow named **HALA Android APK** and a deterministic Unity build entry point. The workflow produces an unsigned development APK for device testing; it is not a Play Store release build.

### One-time setup
1. Obtain a valid Unity license activation file for Unity **6000.7.0f1** from the Unity account/licensing process.
2. Open the repository on GitHub.
3. Go to **Settings > Secrets and variables > Actions > New repository secret**.
4. Set the secret name to `UNITY_LICENSE`.
5. Paste the full contents of the Unity license file as the secret value. Never paste it into a chat, commit, issue, or ordinary repository file.

### Start the build from Android
1. Open the repository's **Actions** tab.
2. Select **HALA Android APK**.
3. Select **Run workflow** on the `main` branch.
4. Wait for the run to finish. A successful run uploads the artifact **HALA-MANOPOLY-Android-ARM64**.
5. Open the completed run, download the artifact ZIP, extract it, and install the APK on the Android device. Android may ask permission to install apps from that source.

If the workflow fails, open the failed job and share the first relevant error lines (hide secrets and tokens). A missing `UNITY_LICENSE` secret, unsupported editor image, package-resolution failure, or C# compile error must be resolved before an APK can be produced.

## Current test boundary
This repository currently contains unavailable/fail-closed adapters for authentication, social, and room services. Therefore live registration, room creation, room discovery, voice chat, moderation, and multiplayer cannot pass end-to-end tests until a real backend and credentials are configured.

A successful Editor smoke-test run or local APK build has **not** been recorded by this commit. Record the Unity Console result and build outcome after running these steps. Never commit keystores, passwords, access tokens, certificates, or production secrets.
