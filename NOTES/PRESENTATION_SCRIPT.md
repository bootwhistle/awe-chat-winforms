# Presentation Script — AWE Chat (~8-10 min)

## 1. Intro (30s)
"This is Assessment Project 2 for SODV2452 — implementing the login, chat window,
message sending, and name persistence features for AWE Chat, on top of the provided
WinForms + TCP starter code."

## 2. Show the starting point (1 min)
- Open `Program.cs`, point out the only things that existed before: the `Main()` method
  with no form being run, and the `sendMessage` TCP helper.
- Mention: no LoginForm, no ChatForm existed at all in the starter.

## 3. Walk through LoginForm code (2 min)
- `LoginForm.cs`: constructor loads any remembered name via `NamePersistenceService`.
- `EnterChatButton_Click`: show the empty-name validation check first.
- `NamePersistenceService.cs`: show the JSON file write/read/delete, and where the file
  lives (`%AppData%\AweChat\userpreferences.json`).

## 4. Walk through ChatForm code (2 min)
- `ChatForm.cs`: constructor takes the name from LoginForm.
- `SendButton_Click`: show the call to `Program.SendMessage` (mention the rename from
  `sendMessage` for naming convention) and `AppendToHistory` using `AppendText`.

## 5. Live demo (3 min)
1. Start Server, show the "Started listening" console output.
2. Start WinFormsApp1 — LoginForm appears.
3. Click Enter Chat with an empty name — show the validation warning.
4. Enter a name, check Remember Me, Enter Chat — show ChatForm appearing, LoginForm
   gone.
5. Send two messages — show both accumulating in history.
6. Show the Server console printing the received message, proving the round-trip.
7. Close the app, relaunch — show the name pre-filled from Remember Me.

## 6. Wrap-up (30s)
"That covers all four required features: login with validation, the chat window,
sending/receiving through the TCP server, and persisting the remembered name across
runs."
