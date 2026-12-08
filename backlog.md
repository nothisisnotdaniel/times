# Times backlog

`/factory next --project Times` runs the first open item, checks it off and records the job id.
Each item is a user story in its own file under `backlog/`, numbered `NNN-slug.md`; the line links it as `#N`.
The order of the lines is the priority. Add items with `python3 factory/tools/job.py add --project Times '<json>'`
(or by hand: write the story file first, then the line), and keep a number once it is given.
`- [?]` items are follow-ups the factory proposed: change `[?]` to `[ ]` to approve one, or delete the line and its file.
`- [h]` items are tasks for you. `(after: #3)` waits until item 3 is done; `(after: Times#5)` names another project's item.

- [x] [#46](backlog/046-prerelease-update-fails.md) Prerelease update fails → 127-prerelease-update-fix
- [x] [#45](backlog/045-redraw-on-terminal-resize.md) Redraw on terminal resize → 128-redraw-on-resize
- [x] [#39](backlog/039-signed-licence-keys-and-pro-gate.md) Signed licence keys and Pro gate → 302-signed-licence-keys
- [x] [#37](backlog/037-hours-per-work-item-as-json.md) Hours per work item as JSON → 303-work-item-hours-json
- [x] [#51](backlog/051-no-prerelease-for-backlog-only-pushes.md) No prerelease for backlog-only pushes → 304-no-prerelease-backlog-pushes
- [x] [#38](backlog/038-end-of-day-ritual.md) End-of-day ritual (after: #37; Context#17) → 305-end-of-day-ritual
- [x] [#6](backlog/006-menu-bar-and-tray-app.md) Menu bar and tray app → 306-menu-bar-tray-app
- [x] [#7](backlog/007-check-in-reminder.md) Check-in reminder (after: #6) → 307-check-in-reminder
- [x] [#1](backlog/001-windows-terminal-check.md) Windows terminal check
- [x] [#2](backlog/002-terminal-layout-check.md) Terminal layout check
- [x] [#3](backlog/003-home-office-or-office.md) Home office or office → 308-home-office-mark
- [x] [#4](backlog/004-one-shot-commands.md) One-shot commands → 126-one-shot-commands
- [x] [#5](backlog/005-monthly-timesheet.md) Monthly timesheet → 309-monthly-timesheet
- [x] [#8](backlog/008-keep-balance-corrections-on-import.md) Keep balance corrections on import → 310-keep-corrections-import
- [x] [#9](backlog/009-fall-back-per-setting.md) Fall back per setting → 311-fallback-per-setting
- [x] [#68](backlog/068-size-check-when-a-day-file.md) Size check when a day file is written → 496-day-file-size-check.7179c2f99df9468cb53d49e768e11f3f
- [x] [#62](backlog/062-tray-confirm-a-booking-made-from.md) Tray: confirm a booking made from the reminder → 498-tray-booking-confirmation.8110fa5eef61419bb95f3d9ffdb2b073
- [x] [#63](backlog/063-tray-remind-again-after-a-missed.md) Tray: remind again after a missed check-in balloon → 499-tray-remind-again.3557f857588b4665980105e0c0bfcec0
- [x] [#10](backlog/010-checkpoint-opens-context-note.md) Checkpoint opens Context note (after: Context#101) → 500-checkpoint-context-note.d9b940aef8c149309e17cf1883fa9908
- [x] [#11](backlog/011-calendar-to-checkpoints.md) Calendar to checkpoints (after: Context#17) → 312-calendar-to-checkpoints
- [x] [#12](backlog/012-dash-test-for-the-prune-script.md) Dash test for the prune script → 313-dash-test-prune-script
- [x] [#49](backlog/049-safer-day-file-loading.md) Safer day-file loading → 314-safer-day-file-loading
- [x] [#14](backlog/014-readme-checksum-guidance.md) README checksum guidance → 316-readme-checksum-guidance
- [x] [#17](backlog/017-skipped-hint-on-empty-days.md) Skipped hint on empty days → 317-skipped-hint-empty-days
- [x] [#19](backlog/019-shared-sanitiser-for-echoed-text.md) Shared sanitiser for echoed text → 318-shared-echo-sanitiser
- [x] [#50](backlog/050-csv-export-file-mode-and-failure.md) CSV export file mode and failure test → 319-csv-export-file-mode
- [x] [#22](backlog/022-progress-line-for-devops-sync.md) Progress line for DevOps sync → 320-devops-sync-progress-line
- [x] [#23](backlog/023-keep-mistyped-token-lines-out-of.md) Keep mistyped token lines out of history → 321-token-lines-out-history
- [x] [#24](backlog/024-don-t-lose-the-devops-token.md) Don't lose the DevOps token on save → 322-keep-devops-token-save
- [x] [#48](backlog/048-help-text-and-colour-fixes.md) Help text and colour fixes → 323-help-text-colour-fixes
- [x] [#28](backlog/028-private-backup-files.md) Private backup files → 324-private-backup-files
- [x] [#29](backlog/029-bound-the-background-event-queue.md) Bound the background event queue → 325-bound-event-queue
- [x] [#30](backlog/030-end-of-day-alert-when-switched.md) End-of-day alert when switched on later → 326-alert-switched-on-later
- [x] [#31](backlog/031-remove-unused-prime-parameters.md) Remove unused Prime parameters → 208-remove-prime-params
- [x] [#36](backlog/036-teams-call-tracking.md) Teams call tracking → 327-teams-call-tracking
- [x] [#40](backlog/040-devops-sync-becomes-pro.md) DevOps sync becomes Pro (after: #39) → 328-devops-sync-pro
- [x] [#42](backlog/042-choose-a-source-licence.md) Choose a source licence
- [x] [#44](backlog/044-one-shot-help.md) One-shot help → 350-one-shot-help
- [x] [#47](backlog/047-windows-prerelease-update-check.md) Windows prerelease update check
- [x] [#52](backlog/052-unknown-key-reason-on-pro-activate.md) Unknown key reason on pro activate → 399-unknown-key-reason-on-pro.e6e3c776773b4d47bc96cd1e3485a4ce
- [x] [#58](backlog/058-show-a-reading-line-before-eod.md) Show a reading line before eod reads Context todos → 501-eod-reading-line.fee66167e9fb4cdb9aa6b304a12891b0
- [x] [#60](backlog/060-tray-no-left-today-row-on.md) Tray: no Left today row on an absent day → 502-tray-absent-left-row.94c2a361e15d46b4bc8511698f4914a1
- [ ] [#61](backlog/061-tray-windows-icon-check-and-handle.md) Tray: Windows icon check and handle cleanup
- [x] [#69](backlog/069-keep-the-home-office-mark-when.md) Keep the home-office mark when import replaces a day → 563-import-keep-homeoffice.c89850057ddd4fa9b9cfb4275e12fbd8
- [x] [#70](backlog/070-name-the-valid-values-when-a.md) Name the valid values when a setting falls back → 562-setting-valid-values.60ad0e3c6ff94a4cb7b32fffacac8d5e
- [ ] [#72](backlog/072-run-the-windows-and-linux-file.md) Run the Windows and Linux file checks in CI
- [ ] [#74](backlog/074-readme-take-the-signing-key-from.md) README: take the signing key from the release tag
- [ ] [#77](backlog/077-sync-send-exits-1-when-a.md) Sync send exits 1 when a work item fails
- [h] [#82](backlog/082-try-teams-call-tracking-with-a.md) Try Teams call tracking with a real Teams
- [ ] [#83](backlog/083-checkpoint-open-the-context-note-without.md) Checkpoint: open the Context note without blocking input
- [x] [#84](backlog/084-run-the-tests-on-pull-requests.md) Run the tests on pull requests → 527-pr-tests.d15962cea1034bb2b5f15c0aebe0de19
- [x] [#85](backlog/085-release-only-from-main-not-from.md) Release only from main, not from a pushed tag → 528-release-from-main.d48a1fb3a5444f518933361141e24aa7
- [ ] [#86](backlog/086-make-restore-work-in-a-fresh.md) Note in CLAUDE.md that restore works in a fresh worktree without ./nupkg
