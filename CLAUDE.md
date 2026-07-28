# SODV2452 — Assessment Project 2: AWE Chat

Bow Valley College Application Development. Building a WinForms desktop chat client
("AWE Chat" / "Awesome Chat") for the fictional "AWE Legal" scenario.

## Status: feature-complete locally, blocked on submission repo access

## Stack
- .NET 6.0 (net6.0-windows for the client, net6.0 for the server) — WinForms + a TCP client/server.
- `Newtonsoft.Json` 9.0.1 (already referenced in the starter) used for name persistence.
- Solution: `Code/Preparations/Forms/WinFormsApp1/WinFormsApp1.sln`
  - **WinFormsApp1** project — the actual chat client (this is what we build).
  - **Server** project — a TCP echo listener on `127.0.0.1:1234`, provided as-is by the
    course as a test simulator. Not modified.

## Environment note
This machine only had .NET 8/9/10 runtimes installed. Since the project targets net6.0,
installed `Microsoft.DotNet.DesktopRuntime.6` (6.0.36) via `winget` to run it locally.
If rebuilding on a fresh machine, that runtime (or a retarget to a newer TFM) is needed.

## How to run locally
1. Start the Server project first (it must be listening before the client can send):
   `cd Code/Preparations/Forms/WinFormsApp1/Server && dotnet run`
2. Start the client: `cd Code/Preparations/Forms/WinFormsApp1/WinFormsApp1 && dotnet run`
3. LoginForm opens — enter a name, optionally check Remember Me, click Enter Chat.
4. ChatForm ("Awesome Chat") opens, LoginForm hides. Type a message, click Send —
   it appends to the history box without clearing prior messages.

## What was built (see assessment_task_02.html / Screenshots.pdf in the parent
`SODV2452-A` folder for the original spec)
1. **LoginForm** (`LoginForm.cs` / `.Designer.cs`) — Name textbox, Remember Me checkbox,
   Enter Chat button. Empty name → `MessageBox` validation warning, doesn't proceed.
2. **NamePersistenceService** (`NamePersistenceService.cs`) — saves `{"Name": "..."}` to
   `%AppData%\AweChat\userpreferences.json` when Remember Me is checked; deletes the file
   if unchecked; LoginForm loads it on startup to prefill the name + checkbox.
3. **ChatForm** (`ChatForm.cs` / `.Designer.cs`) — read-only multiline history TextBox,
   message TextBox, Send button. Send calls `Program.SendMessage` (renamed from the
   starter's `sendMessage` per the assessment's explicit naming-convention requirement)
   and appends the sent text to history via `AppendText` (never overwrites `Text`).
4. **Program.cs** — added `Application.Run(new LoginForm())` (was missing entirely in
   the starter — `Main()` only called `ApplicationConfiguration.Initialize()`).

## Known gap — submission repo
The assessment page links `https://github.com/hamzawey/BVC_App_Dev/tree/Task_2_Initial_code`
for forking + PR submission. As of 2026-07-27 that repo 404s (confirmed both with and
without the branch; the `hamzawey` account itself is real and active, so it's likely
private, renamed, or the assessment page is a stale D2L export). **Do not attempt to
guess a replacement URL** — this needs to come from the instructor/D2L, not be inferred.

Once the real repo is confirmed:
- This local repo (`C:\Users\bootw\SODV2452-A\BVC_App_Dev`) is already a git repo,
  branch `srian-fernando` off a `master` that mirrors the starter zip exactly.
- Add the real repo as a remote, rebase/reset onto its actual `Task_2_Initial_code`
  branch tip (in case the real starter differs from the zip), replay these commits,
  push, and open the PR.
- Submission name format required: `lastname_firstname_assessment_part_1`.

## Not yet done
- No automated tests (screenshots-driven manual verification only, matching how this
  course's other assessments have been evidenced).
- Haven't reconfirmed against the real repo's starter code once it's found — there's a
  chance it differs slightly from the zip (e.g. TargetFramework, existing files).
