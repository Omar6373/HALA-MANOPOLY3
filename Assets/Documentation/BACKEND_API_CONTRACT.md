# HALA MANOPOLY — Backend API Contract (Implementation Gate)

**Studio:** ASHURIAN STUDIO  
**Client:** Unity 6.7 LTS / C# / Android ARM64  
**Repository:** Omar6373/HALA-MANOPOLY3  
**Status:** Contract proposal; no production backend is connected yet.

## Purpose

This document turns the approved client service interfaces into a provider-neutral backend contract. It does not claim that endpoints, database tables, authentication, voice, or multiplayer are already deployed. The client must remain fail-closed until a real HTTPS API and server-side identity provider are configured.

## Global requirements

- HTTPS only. Never ship service-role keys, database admin keys, or provider secrets in the Unity client.
- Authenticate protected requests with short-lived bearer access tokens; refresh and secure token storage belong to the selected identity SDK/provider.
- The server derives the acting player ID from the verified token. Ignore client-supplied actor IDs, balances, membership levels, roles, permissions, presence, and game outcomes.
- Use structured JSON errors: `{ "error": { "code": "…", "message": "…" } }`.
- Mutating requests should support an idempotency key where retries could duplicate an action.
- Apply server-side rate limits, input validation, ownership checks, audit logs, and abuse controls.
- Paginated list responses use `items` and an optional `nextCursor`.
- Do not return private account data in public player or room discovery responses.
- The Unity client must show unavailable/error states instead of inventing success or sample data.

## Authentication

| Method | Route | Purpose |
|---|---|---|
| POST | `/v1/auth/register` | Register with email, password, and display name |
| POST | `/v1/auth/sign-in` | Authenticate an existing account |
| POST | `/v1/auth/password-recovery` | Request a recovery email |
| POST | `/v1/auth/sign-out` | Revoke the current refresh/session token |
| POST | `/v1/auth/refresh` | Exchange a valid refresh token |

Registration and sign-in responses must return the provider session result and canonical server profile. Email verification policy, password policy beyond the client-side minimum, refresh-token rotation, recovery expiry, and account lockout policy must be decided and enforced by the backend before production.

## Player profile and social graph

| Method | Route | Purpose |
|---|---|---|
| GET | `/v1/me` | Canonical player profile and server-owned balances/membership |
| PATCH | `/v1/me/profile` | Update only permitted display name/avatar/frame fields |
| GET | `/v1/players/search?q=&limit=&cursor=` | Search by public name or player ID |
| GET | `/v1/friends` | Accepted friends and server presence |
| GET | `/v1/friend-requests?direction=incoming|outgoing` | Incoming/outgoing requests |
| POST | `/v1/friend-requests` | Send a request |
| POST | `/v1/friend-requests/{requestId}/accept` | Accept an incoming request |
| POST | `/v1/friend-requests/{requestId}/reject` | Reject an incoming request |
| DELETE | `/v1/friend-requests/{requestId}` | Cancel an outgoing request |
| DELETE | `/v1/friends/{playerId}` | Remove a friend |

The server must prevent self-requests and duplicate relationships, validate request direction/ownership, enforce privacy and block lists, and rate-limit search and mutations. Presence is server-derived. Watch actions remain limited to Manopoly, Chess, and Table; Domino is excluded.

## Voice rooms

| Method | Route | Purpose |
|---|---|---|
| GET | `/v1/rooms` | Discover/search rooms with tab, category, language, friend filter, limit, cursor |
| GET | `/v1/me/room` | Fetch the current player's one owned room |
| GET | `/v1/rooms/{roomId}` | Fetch authoritative room detail, seats, members, permissions |
| POST | `/v1/rooms` | Create the player's one free room |
| POST | `/v1/rooms/{roomId}/join` | Join a room; private rooms require password |
| POST | `/v1/rooms/{roomId}/leave` | Leave a room |
| GET | `/v1/agents` | Fetch agent listings |

Room invariants:
- One free owned room per player. Room ID equals the owner's player ID and remains stable.
- No room deletion, ownership transfer, temporary closure, or room rating.
- Hidden rooms must be excluded from discovery/search and manageable by their owner.
- The server enforces room capacity by level: 10→50, 20→150, 25→250, 35→500, 40→1,000, 60→50,000.
- Default microphone seats are 10; level 50 unlocks 20.
- Tags are limited to 500 characters; rules to 1,000 characters.
- A private room requires a password. Passwords must be hashed server-side and never returned.
- First-time entrants must accept room rules before joining is finalized.

## Room seats and moderation

| Method | Route | Purpose |
|---|---|---|
| POST | `/v1/rooms/{roomId}/seats/{seatIndex}/take` | Atomically claim an available microphone seat |
| POST | `/v1/rooms/{roomId}/seats/{seatIndex}/leave` | Leave a microphone seat without leaving the room |
| PUT | `/v1/rooms/{roomId}/seats/{seatIndex}/lock` | Lock/unlock a seat, permission-gated |
| POST | `/v1/rooms/{roomId}/moderation` | Mute, kick, ban, or role change |

The server returns the current user's permission snapshot; the client never determines role authority. Enforce one co-owner, at most seven moderators, owner immunity, role hierarchy, individual mute/kick/ban permissions, and atomic seat claims. Co-owner/moderator bans are fixed at two hours. Owner temporary-ban duration values remain unspecified by the owner's supplied specification and must not be invented; permanent owner bans are a separate action.

## Realtime, chat, voice and music — not yet contracted

The existing client screens reserve space for chat and voice but do not implement a transport. Before implementation, select and document a realtime provider and define authenticated room event schemas for:
- member join/leave and room snapshots;
- seat claim/release/lock events;
- moderation and system notices;
- chat create/edit/delete/reaction/reply/mention events;
- voice signaling, mute/speaking state, reconnect and background audio;
- room invitations with 30-second expiry.

Audio transport, noise suppression, echo cancellation, persistent Android notification controls, MP3 playback arbitration, and reconnect behavior require a real provider and device tests. Do not simulate them as working features.

## Matchmaking and games — not yet contracted

The server must own matchmaking, entry-fee charging, game state, turn validation, and outcomes. Match filters are game, player count, and entry fee. Manopoly and Domino support 2 or 4 players; Chess and Table support 2. Search timeout is 120 seconds. Timeout/cancel must not charge an entry fee or start an incomplete match. A local pass-and-play prototype is not production gameplay.

## Client integration sequence

1. Select and provision the backend/identity/realtime provider.
2. Create development and production HTTPS environments and secrets outside the repository.
3. Implement server endpoints and automated authorization/rate-limit tests.
4. Implement Unity adapters for `IHalaAuthenticationService`, `IHalaSocialService`, and `IHalaRoomService` using a shared HTTPS transport.
5. Wire adapters through a single composition root; remove hard-coded unavailable adapters only after endpoint health checks succeed.
6. Add contract tests and negative authorization tests.
7. Run Unity compilation, editor smoke tests, cloud Android build, and install/device verification.
8. Keep production features disabled until their backend and realtime tests pass.

## Explicit blockers

- No production backend provider has been selected.
- No API base URL, identity configuration, database, or server credentials are configured.
- No realtime voice/chat provider is configured.
- Unity compilation and the current Android cloud build have not yet been verified in this document.

This contract is a planning and implementation boundary, not evidence that the services are live.
