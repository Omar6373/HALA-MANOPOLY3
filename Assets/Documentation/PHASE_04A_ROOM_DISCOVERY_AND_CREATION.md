# Phase 4A — Voice Room Discovery and Creation Foundation

## Implemented
- Added room domain models for tabs, categories, languages, visibility, membership and room summaries.
- Added room search filters for tab, room name/room ID/owner ID query, category, language and friends-in-room.
- Added Discover, Popular, Suggested, My Room and Agents tabs.
- Added room result cards showing room ID, owner ID, category, language, member capacity, microphone occupancy and room level.
- Added join/open action contract.
- Added room creation form with name, optional private-room password, description, rules, tags, category, language and visibility.
- Client validation enforces name length (3–40), private password presence, tags max 500 characters and rules max 1,000 characters.
- Added approved capacity milestones and microphone seat rule: default 10, 20 at level 50.
- Connected Rooms bottom navigation to the room hub.
- Added fail-closed service adapter; no sample rooms or fake owner/member data are generated.

## Approved constraints captured
- One free room per player.
- Room ID equals owner player ID and remains stable.
- No room deletion, ownership transfer, temporary closure or room rating.
- Categories: General Chat, Games, Dating, Competitions, Chit-chat, Entertainment.
- Languages: Arabic, English, Sorani Kurdish.
- Capacity: level 10 = 50; 20 = 150; 25 = 250; 35 = 500; 40 = 1,000; 60 = 50,000.
- Level 50 unlocks 20 microphone seats; otherwise default 10.

## Proposed API mapping (not live endpoints)
- `GET /v1/rooms?tab=&q=&category=&language=&friendsOnly=&limit=&cursor=`
- `GET /v1/rooms/mine`
- `POST /v1/rooms`
- `POST /v1/rooms/{roomId}/join`
- `POST /v1/rooms/{roomId}/leave`
- `GET /v1/rooms/agents`

The backend must enforce room ownership, one-room-per-player, stable room ID = authenticated owner ID, visibility/password rules, capacity, membership, hidden-room exclusion, level and microphone-seat entitlements. Never accept owner ID or room ID authority from the client.

## Not yet implemented
- Actual backend adapter, room database, live discovery and presence.
- Room image/background selection and upload.
- Favorites ordering and full My Room ordering (owner room, up to two favorites, then joined rooms).
- Hidden room management and blocked-word configuration.
- Password prompt during private-room join.
- Room detail view and microphone seat interaction.
- Voice transport, moderation, chat, invitations, music, gifts and events.
- Unity compile, automated tests and Android build/device verification.

## Status
This is a client and API-contract foundation only. It is not a live voice-room service and does not claim voice calling works.
