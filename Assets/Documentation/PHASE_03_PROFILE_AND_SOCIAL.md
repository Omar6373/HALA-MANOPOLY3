# Phase 3 — Player Profile and Social Graph

## Implemented client foundation
- Player profile view: display name, player ID, guest/registered state, level, gold, jewels, VIP status and AL FAKHER level.
- Social tabs: My Profile, Friends, Friend Requests, Search.
- Search accepts player name or player ID and sends a bounded request (default limit 20).
- Player rows support add-friend and remove-friend actions based on server-provided friendship state.
- Incoming requests expose accept and reject actions.
- Outgoing requests expose cancel action.
- Presence labels cover online, voice room (including room name), playing Manopoly, Chess, Table, Domino, offline and unknown.
- Spectating policy helper permits Manopoly, Chess and Table only; Domino is excluded.
- Guest sessions can view their local guest profile but cannot search or mutate the social graph.
- Added service contracts for profile fetch/update, player search, friends, incoming/outgoing requests, sending/accepting/rejecting/cancelling requests and removing friends.
- Added fail-closed service adapter. It reports the social API is not configured and never supplies fake players or friend lists.
- Lobby profile and friends navigation open the social hub.

## Server integration contract
The production adapter must authenticate every request with a server-validated session token. Suggested REST mapping (implementation proposal, not live endpoints):
- `GET /v1/me` — canonical profile and balances.
- `PATCH /v1/me/profile` — permitted profile fields only (display name/avatar/frame).
- `GET /v1/players/search?q=&limit=&cursor=` — search by player name or public player ID.
- `GET /v1/friends` — accepted friend list and presence.
- `GET /v1/friend-requests?direction=incoming|outgoing` — request lists.
- `POST /v1/friend-requests` — send request.
- `POST /v1/friend-requests/{requestId}/accept` — accept.
- `POST /v1/friend-requests/{requestId}/reject` — reject.
- `DELETE /v1/friend-requests/{requestId}` — cancel outgoing request.
- `DELETE /v1/friends/{playerId}` — remove friend.

## Required server-side protections
- Never trust client-supplied player IDs, balances, membership levels, badges, presence, or relationship state.
- Verify ownership and request direction for accept/reject/cancel.
- Enforce one friendship relationship per player pair and prevent self-requests.
- Apply search rate limits, pagination, abuse controls, block lists, and privacy settings.
- Do not expose email or private account fields in public player search.
- Presence and room/game state must come from authoritative services.
- Use idempotency or safe retry behavior for social mutations.

## Current limitations
- No backend provider, API base URL, database schema, token SDK, or production adapter is configured.
- The service adapter intentionally returns an unavailable result; profile/session data currently shown is local guest session data.
- No server profile editing controls are exposed yet; update contract is defined for backend integration.
- Unity compile, interaction tests, API tests, and Android device build remain pending.
