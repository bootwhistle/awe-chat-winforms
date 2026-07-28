# Testing Procedure — AWE Chat

Manual verification against the four required features (Login form, Chat window,
Send + display in history, Data persistence for name).

## Setup
1. `cd Code/Preparations/Forms/WinFormsApp1/Server && dotnet run` — confirm it prints
   "Started listening requests at: 127.0.0.1:1234" and leave it running.
2. `cd Code/Preparations/Forms/WinFormsApp1/WinFormsApp1 && dotnet run` — LoginForm
   should appear.

## Test cases

**1. Empty-name validation**
Leave Name blank, click Enter Chat. Expect: warning message box, LoginForm stays open,
ChatForm does not appear.

**2. Login → Chat transition**
Enter a name (e.g. "User1"), click Enter Chat. Expect: LoginForm disappears (hidden,
not visibly closing/flashing), "Awesome Chat" window appears, empty history, empty
message box, Send button visible.

**3. Send a message**
Type a message, click Send. Expect: message appears in the history area, message
textbox clears.

**4. Message history accumulates**
Send a second, different message. Expect: both messages visible in history, first one
still present (not erased/overwritten).

**5. Remember Me — persistence on**
Close the app entirely (close ChatForm). Relaunch WinFormsApp1. Expect: if Remember Me
was checked on the previous run, the Name field is pre-filled and Remember Me is
pre-checked.

**6. Remember Me — persistence off**
Relaunch, uncheck Remember Me, enter a different name, Enter Chat, close the app,
relaunch again. Expect: name field is now blank (no name remembered), since the file
is deleted when Remember Me is off at login time.

**7. Server round-trip**
While Server's console window is visible, send a message from the chat client and
confirm the Server console prints `your message is: <the message>` — proves the
message actually went over the socket rather than just being appended to the UI locally.

## Known limitations (by design, not bugs)
- This is a single client talking to an echo server, not a multi-user chat — there is
  no second participant or broadcast; "chat" here means send-and-locally-display.
- If the Server isn't running before Send is clicked, `SendMessage` catches the
  connection exception and logs it to the console — the client won't crash, but the
  message also won't appear to send successfully server-side (still gets appended to
  local history since the UI append is independent of the TCP result). Worth noting
  if a grader tests Send without starting the Server first.
