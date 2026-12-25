# Phase 2 — Account Foundation

## Implemented
- Account/profile data contracts for player ID, display name, email, avatar/frame references, level, gold/jewel balances, VIP and AL FAKHER status.
- Authentication request/result models and explicit states: signed out, signing in, registering, signed in, password recovery and failed.
- Input validation for email, password length (minimum eight characters), and display name length (3–24 characters).
- Authentication provider interface for sign-in, registration, password recovery and sign-out.
- Fail-closed unavailable provider. Until a real identity backend is selected and configured, every auth request returns an explicit unavailable result; it never creates a local account or pretends to sign in.
- Account entry UI with sign-in, registration and password-recovery modes.
- Lobby top-bar account action opens the account screen.

## Security boundaries
- Passwords are passed only to the provider interface for the duration of the request; this UI does not persist them.
- No password or authentication token is written to PlayerPrefs or project files.
- Session holder is in-memory only. A production identity SDK must own secure token persistence and refresh.
- Profile balances and membership fields are data contracts only. They are not authoritative until returned by the backend.

## Not implemented / not verified
- No identity provider or backend has been selected.
- No email verification, password reset email delivery, account database, token refresh, anti-abuse controls or server-side rate limits are active.
- No real profile screen or account data is available until authentication is connected.
- Unity compilation, interaction testing and Android build remain pending.

## Backend integration gate
Before enabling account creation, choose and configure the production identity provider, define player ID issuance and email verification policy, secure server-side profile storage, and implement provider-side rate limiting and session revocation. Never trust client-supplied balances, membership levels, player IDs or moderation roles.
