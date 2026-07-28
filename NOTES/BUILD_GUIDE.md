# Build Guide — AWE Chat (Assessment Project 2)

## Design decisions and why

**Persistence: local JSON file, not a real DB engine.**
The spec says "you can use a local database" but the starter's `.csproj` already
references `Newtonsoft.Json` (unused in the starter code). Reading that as a hint,
persistence is a single JSON file at `%AppData%\AweChat\userpreferences.json`
(`NamePersistenceService.cs`) rather than standing up SQLite/LocalDB for what's
just one string value. Decided with the user rather than assumed.

**Hide, not close, on login → chat transition.**
Screenshot spec says "the previous form should be hidden" on entering chat — used
`Hide()` on LoginForm, `Show()` on ChatForm (not `Close()`), matching that literally.
When ChatForm closes, LoginForm is closed too (`chatForm.FormClosed += (s,e) => Close();`)
so the whole app exits cleanly rather than leaving an invisible hidden window running.

**No name prefix on chat messages.**
The screenshots (steps 5–6 in Screenshots.pdf) show raw message text in history with
no "username: " prefix, even though the user's name is known at that point. Followed
the screenshots exactly rather than adding a prefix that wasn't shown.

**Server project untouched.**
`TCPServer.cs`'s `cleanMessage` method is also camelCase, technically violating the
same naming convention the assessment calls out — but the assessment frames Server as
"a server simulator the backend team created," i.e. not part of what's being submitted/
graded here. Only `WinFormsApp1`'s `sendMessage` → `SendMessage` was renamed.

**Read-only multiline TextBox for history, not a ListBox.**
The screenshots show a plain scrolling text area with no per-item selection highlighting
or borders between entries — matches a `TextBox` with `Multiline=true, ReadOnly=true`
more closely than a `ListBox`. Appending via `AppendText`, never resetting `.Text`, so
prior messages are never erased (this was screenshot #6's explicit point).

## File map

| File | Purpose |
|---|---|
| `WinFormsApp1/Program.cs` | Entry point; `SendMessage` TCP helper (renamed from `sendMessage`); now calls `Application.Run(new LoginForm())` |
| `WinFormsApp1/LoginForm.cs` / `.Designer.cs` | Name entry, Remember Me, validation, hands off to ChatForm |
| `WinFormsApp1/ChatForm.cs` / `.Designer.cs` | Message history + Send, calls `Program.SendMessage` |
| `WinFormsApp1/NamePersistenceService.cs` | JSON file read/write/delete for the remembered name |
| `Server/TCPServer.cs` | Provided TCP echo simulator — unmodified |

## Local run

See CLAUDE.md "How to run locally" — short version: run Server first, then
WinFormsApp1, both via `dotnet run` from their respective folders.
