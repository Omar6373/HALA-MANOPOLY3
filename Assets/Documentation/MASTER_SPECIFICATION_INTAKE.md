# HALA MANOPOLY — Master Specification Intake
**Studio:** ASHURIAN STUDIO  
**Repository:** Omar6373/HALA-MANOPOLY3  
**Engine:** Unity 6 LTS / C#  
**Target:** Android ARM64, Portrait  
**Development:** Cloud-only

## Authority
The owner's latest master specification is the source of truth. This document records the implementation baseline and prevents prototype assumptions from overriding approved requirements.

## Non-negotiable product rules
- One unified social gaming application; do not split games into separate apps.
- Only four games: Manopoly, Domino, Chess, Table. Never add Ludo.
- Premium charcoal / smoky black / muted orange / metallic gold / warm white / dark bronze identity.
- No blue, green, or purple as primary brand colors.
- Cairo Arabic typography, full RTL, Arabic and English; architecture must allow Sorani Kurdish.
- Preserve the approved HM logo; do not redesign it or add other studio identities.
- Portrait Android ARM64; prioritize visual quality with balanced mobile performance.
- No fake controls, decorative-only functionality, or claims of completion without implementation and tests.
- Do not invent or alter product rules where the specification is silent.

## Platform navigation
Top bar order: Settings, Store, add-jewels, jewels balance, add-gold, gold balance, profile image, player level badge.
Bottom navigation: Games, Rooms, Friends, Events.
The games home must use the specified upward-open curved carousel with touch drag and a focused selected game; do not substitute a conventional horizontal list.

## Games and matchmaking
- Manopoly: 2 or 4 players.
- Domino: 2 or 4 players.
- Chess: 2 players.
- Table: 2 players.
- Server-authoritative matchmaking filters by game, player count, and entry fee.
- Timeout: 120 seconds; cancel or timeout must not charge an entry fee or start an incomplete match.
- Match UI shows required slots, found players, searching slots, timer, and cancel action.
- Game rules and outcomes must be validated by the server; a local pass-and-play prototype is not the production game.

## Friends
Single page with Friends, Requests, Search tabs; search by player name or ID.
Friend presence distinguishes online, in voice room, playing, and offline. Show watch actions only for Manopoly, Chess, and Table; never for Domino. Presence is server-driven.

## Voice-room discovery and ownership
Tabs: Discover, Trending, Suggested, My Room, Agents. Search by room name, room ID, owner ID; category filters and friends-in-room filter.
Each player may create one free room only. Room ID equals owner player ID and remains stable. No room deletion, ownership transfer, temporary closure, or room rating.
My Room ordering: owner's room, up to two favorites, then rooms the player joined.
Room creation fields: name, image, background, public/private and optional password, category, language, description, rules, tags. Categories: General Chat, Games, Meeting People, Competitions, Conversations, Entertainment. Languages: Arabic, English, Sorani Kurdish. Tags max 500 chars; rules max 1,000 chars. First-time entrants must accept room rules.
Owner-defined blocked words; hidden rooms are excluded from discovery/search and can be unhidden from a management list.

## Room capacity and microphones
Default 10 microphone seats; maximum 20 at room level 50. All seats remain visible, including empty and locked seats.
Room capacity table:
- Level 10: 50 members
- Level 20: 150
- Level 25: 250
- Level 35: 500
- Level 40: 1,000
- Level 50: unlock 20 microphone seats
- Level 60: 50,000
Room XP rises progressively and becomes very difficult after level 20. Room level never decreases; no owner rewards for level-ups.
Seat layout: five left and five right in inward-facing arcs; chat occupies the lower quarter, with no mic seats there. Empty seats use subtle gold outline and slow circular light; occupied seats show avatar/name and badges; speaking state animates avatar frame without a volume meter. Locked seats show a 3D gold lock.
Seat interactions, invitations, 30-second invite expiry, seat lock/unlock notices (5 seconds), and member self-actions follow the owner's specification. Leaving a mic seat does not leave the room.

## Moderation and room chat
Roles: owner, one co-owner, seven moderators. Owner assigns individual permissions for mute, kick, and ban. Co-owner/moderator bans last two hours; owner may issue temporary or permanent bans. Only owner sends room-wide announcements and pins chat messages; pin cost 50 jewels for two minutes.
Member list supports search and privileged-member pinning. Login/logout history is retained seven days. Owner may enable auto-kick after 30 inactive days.
Chat layout: lower quarter, 80% transparent black, newest at bottom, scroll history without forced jump on incoming messages. Messages show avatar, name, bubble, and text; no timestamps. Composer remains above keyboard. Bottom controls preserve the specified order and affordances.
Messages support edit without time limit, edited marker, permission-based delete, copy, reply excerpt, like/laugh/heart reactions, @mention notification, and no in-chat search. Images are VIP-only; stickers available to all; no GIFs or recorded voice messages. Room notifications can be muted without muting live audio while inside the room.
System notices, moderation notices, room-change notices, gift notices, and their five-second visibility rules follow the owner's detailed specification.

## Room member card
Shows avatar/frame, decorative banner, name, ID, badges, and applicable friend/message/gift actions. It does not show statistics, general level, online status, or a magic card. Role actions are permission-gated exactly as specified.

## Room backgrounds, gifts, events, music, voice
- Two free backgrounds per room owner; additional permanent backgrounds are purchased with jewels. Seasonal backgrounds remain owned permanently after purchase.
- 3D gifts paid in jewels; sender pays full value, recipient receives 50%, platform receives 50%. Room gift boards show top 10 senders/receivers and reset Friday 00:00 Iraq time. Global gift leaderboard rewards top three 20,000 / 10,000 / 5,000 jewels and pays Thursday 00:00 Iraq time (start of Friday).
- Events: gift rounds, quizzes, activity challenges; max two hours; live leaderboard and post-event results; no archive. Polls are live and permission-controlled.
- Each player has an independent MP3 library imported from Android files. Only one room member may play music at a time; only the initiating player controls playback. Music stops when that player leaves the mic seat.
- Voice target: up to 10 speakers, always-on noise suppression, echo cancellation, adaptive quality, background audio, Android persistent notification controls, reconnect behavior, and rejoin prompt. These require real audio/backend integration, not UI simulation.

## Player profile and memberships
Profile includes avatar/frame, banner, name, ID, badges, membership, level, statistics, achievements, titles, gift boards, and personal voice room. Sent and received gifts are separate, deduplicated by gift type, ordered by value.
VIP is separate from AL FAKHER; VIP includes friend match invitations, VIP table access, and VIP-only room image sharing.
AL FAKHER has six levels. The supplied message ends during Part 19 after stating two points per $1; remaining level thresholds, benefits, durations, and renewal details are not present in this intake and must not be invented.

## Implementation and quality gates
1. Product architecture and data contracts.
2. Design system, localization, RTL, navigation, and approved game carousel.
3. Account/profile/friends and presence.
4. Room discovery, creation, membership, moderation, chat.
5. Real-time voice, background operation, music.
6. Gifts, store, economy, memberships, events, leaderboards.
7. Server-authoritative matchmaking and each of the four games.
8. Android optimization, security, QA, and release.
Every phase must import and compile in Unity, pass its tests, and be verified in a cloud build before it is called complete.

## Existing prototype warning
Any previously committed local Manopoly pass-and-play prototype is experimental only. It is not the approved production ruleset, is not server-authoritative, and must not be represented as the completed Manopoly game.
