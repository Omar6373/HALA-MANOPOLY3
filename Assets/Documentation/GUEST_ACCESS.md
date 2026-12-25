# Guest Access — Phase 2 Addition

## Implemented
- Added a visible **الدخول كضيف** action to the account screen.
- Guest entry creates an in-memory guest profile with a generated temporary identifier, display name "زائر", level 1, and zero gold/jewels.
- Guest state is distinct from authenticated account state.
- The lobby receives the guest profile and displays the temporary guest identifier.
- Guest entry closes the account overlay and returns to the lobby.
- Reopening the account screen remains possible from the top bar.

## Limits and data handling
- Guest identity is local to the current app session; it is not registered with a server.
- No cloud save, friends, room ownership, purchases, VIP/AL FAKHER privileges, or server matchmaking entitlement is implied.
- Guest balances are zero and are not authoritative currency.
- The guest identifier is regenerated when a new in-memory guest session is created.
- Converting a guest into a registered account requires a future backend linking flow and must preserve data only after server confirmation.

## Verification
- GitHub read-back confirms the guest model, session, UI and lobby integration are present on main.
- Basic brace-count checks match in the edited C# files.
- Unity Editor compilation, Android build and on-device interaction tests have not yet been run.
