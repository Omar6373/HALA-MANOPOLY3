# Phase 4B — Room Interior, Microphone Seats and Member Controls

## Implemented client foundation
- Added room detail models for members, microphone seats, current-player identity, role, permissions and moderation requests.
- Added room interior screen opened after a successful server-authorized join.
- Renders every seat returned by the server. Default 10-seat layout is split into five left and five right; the layout also accommodates the 20-seat level-50 unlock.
- Empty seats request microphone access; occupied current-player seat requests leaving the mic; other occupied seats open member actions; locked seats can be unlocked only with server-provided permission.
- Added owner/moderator seat-lock mode for empty seats, gated by the server-provided CanLockSeats permission.
- Added member list and permission-gated actions for mute, kick, ban, moderator assignment/removal and owner-only co-owner assignment/removal.
- Co-owner/moderator ban action is fixed to the approved two-hour duration (7,200 seconds); owner permanent ban is a separate action.
- Room chat area is reserved in the lower quarter but remains a clearly marked placeholder until a real chat transport is implemented.
- Added service contracts for room details, microphone enter/leave, seat lock/unlock and member moderation.

## Authority and security
- Client does not decide who is owner, co-owner or moderator. The server returns the current user's permission snapshot.
- Client does not fabricate members, avatars, seat occupancy or speaking state.
- Server must enforce one co-owner, maximum seven moderators, role hierarchy, owner immunity, action-specific permissions and all ban durations.
- Server must reject moderation requests targeting the room owner, unauthorized actors, stale membership, or invalid role transitions.
- Seat claims must be atomic on the server to prevent two players occupying the same seat.
- The server owns voice signaling, mute state, speaking state and reconnect state.

## Suggested API mapping (proposal only)
- `GET /v1/rooms/{roomId}` — detail snapshot, members, seats, permissions.
- `POST /v1/rooms/{roomId}/seats/{seatIndex}/take`
- `POST /v1/rooms/{roomId}/seats/{seatIndex}/leave`
- `PUT /v1/rooms/{roomId}/seats/{seatIndex}/lock`
- `POST /v1/rooms/{roomId}/moderation` — action and target player ID.

## Not yet implemented
- Actual API adapter, realtime room events and database.
- Audio transport, microphone permission flow, mute/unmute audio, noise suppression and echo cancellation.
- Member card actions for profile/message/gift.
- Room rules acceptance prompt, blocked-word enforcement, chat messages and composer.
- Owner configurable individual permissions for mute/kick/ban.
- Owner temporary-ban duration selector (the specification does not state the duration values).
- Seat invitations and 30-second invite expiry.
- Seat occupied/empty visual animation and real avatar/frame assets.
- Unity compilation, play-mode testing and Android build/device verification.

## Status
This is the room interior UI and service contract foundation only. It is not a functioning voice room until a backend and real-time voice provider are connected.
