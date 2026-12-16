# Notes for Claude

- Code, names (classes, methods, files, folders) and comments are in **English**.
  Conversations and explanations with the project owner are in **French**.
- UI texts live in `Languages/*.json` and are read with `Texts.Get` / `Texts.Format`: never
  write a user-facing text directly in the code. English (`en.json`) is the reference file and the
  fallback; keep `fr.json` and `en.json` in step (same keys).
- WPF on .NET Framework 4.8, x86. No new dependency without asking.
- Pull the latest `main` before coding. One roadmap step per branch.
- Code cannot be compiled or tested on Windows from the cloud: always say what was not
  compiled or not tested, and never promise untested behaviour.
- The personal dictionary stays out of the public repository. Typed text is never logged. Gaze data is never saved
  (no positions file, no gaze coordinates in the log): eyetracker licence.
- Docs: every explanatory file in English (name.md) and French (name.fr.md), each linking to the
  other: README, CONTRIBUTING, THIRD-PARTY-NOTICES, docs/user-guide, docs/architecture,
  docs/manual-tests. Update both with the code (see CONTRIBUTING.md, Documentation).
- See CONTRIBUTING.md for the general rules.
- **Releasing a version**: workflow *Release* on GitHub with the number, review the
  draft, then "Publish release".
  **Then, once the setup is published, update the kopol.xyz website** (owner's clone
  `D:\TRAVAIL\KOPOL.XYZ`, follow its `CLAUDE.md`): pages `prunel/index.html` and
  `en/prunel/index.html`, download links (`…/releases/latest` today, or
  `…/releases/download/vX.Y.Z/Prunel-X.Y.Z-setup.exe`), the "Version …" line, and texts or
  screenshots if features changed. Check that the setup link works before merging the website pull request: merging puts
  it online at OVH.
