# Phase 1 — Product Foundation

Repository: `Omar6373/HALA-MANOPOLY3`  
Engine target: Unity 6 LTS (`6000.7.0f1`)  
Platform target: Android ARM64, portrait  
Product: HALA MANOPOLY — ASHURIAN STUDIO

## Implemented in this phase
- Canonical identifiers for the four approved games only: Manopoly, Domino, Chess, Table.
- Player-count constraints: Manopoly 2/4, Domino 2/4, Chess 2, Table 2.
- Spectating capability metadata: Domino explicitly does not support spectating; Chess and Table do.
- Shared product constraints for matchmaking timeout and room roles/microphone seats.
- Central visual tokens for the approved charcoal, smoky black, muted orange, metallic gold, warm white and bronze palette.
- Portrait reference resolution and Cairo/RTL design defaults recorded centrally.

## Deliberately not claimed
- No Unity Editor compile has been run in this environment.
- No Android APK has been built or device-tested in this phase.
- No backend, accounts, voice transport, purchases, matchmaking service or server-authoritative game logic is implemented by these definitions.
- The current lobby and local Manopoly sample remain prototypes until replaced and verified against the complete specification.

## Acceptance checks for the next phase
1. Import the repository in the configured Unity 6 Editor without compile errors.
2. Verify the catalog returns exactly four unique games.
3. Verify each game's allowed player counts against the master specification.
4. Verify no prohibited game or brand color is introduced into the shared design system.
5. Implement the curved game carousel and real navigation views on top of these shared definitions.


## Phase 2 progress — lobby interaction shell
- Added `HalaCurvedGameCarousel.cs`: touch drag, selected-card focus, side-card treatment, and upward-open arc positioning.
- Replaced the previous static four-row game list with the carousel in `HalaLobbyBootstrap.cs`.
- Added the approved eight-item top-bar order and four bottom-navigation destinations.
- The Manopoly selection opens the existing local experimental prototype; the other game selections are explicitly identified as not implemented.
- Rooms, Friends, and Events currently show a transparent not-yet-implemented state. No fake room/player/event data is displayed.
- Profile, settings, store, and currency actions explain that their account/backend integrations are not connected yet.

### Verification status
- GitHub read-back confirms the four affected C# files exist on `main`.
- Basic source integrity check: opening and closing brace counts match in each file.
- This is not a substitute for Unity compilation, UI interaction testing, or an Android device build. Those remain pending in Unity Editor / Unity Build Automation.
