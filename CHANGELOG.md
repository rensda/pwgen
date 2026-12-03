# Changelog

## 1.5.0 – 2026-12-03

New look on Windows and macOS. Settings are unchanged.

### New look

- Windows: Windows 11 style with white cards on a light grey background (dark grey in dark mode),
  on/off switches instead of check boxes, a modern length slider, a rounded strength bar, rounded
  buttons and a language menu. Long passwords wrap onto up to three lines instead of scrolling.
- macOS: the password sits on a card at the top, the options are in the usual Mac grouped list
  with switches, Regenerate, Copy and Generate & Copy are in the toolbar, and language and
  appearance moved to PWGen → Settings… (⌘,).
- Settings, shortcuts and behaviour are unchanged.

- PWGen is open source: licensed under Apache 2.0 or MIT, at your option (`LICENSE-APACHE`,
  `LICENSE-MIT`). The app itself is unchanged.
- Weekly security review: CodeQL checks the C# and Swift code and the workflows every Monday and on
  every push and pull request. Dependabot proposes updates for the GitHub Actions every Monday.
  Dependabot alerts and secret scanning with push protection are on.
- Vulnerabilities can be reported privately through the Security tab (see `SECURITY.md`).

## 1.4.2 – 2026-12-02

Security hardening. Settings are unchanged.

### Clipboard

- Windows: a copied password no longer appears in the clipboard history (Win+V) and is not synced
  to other devices through the cloud clipboard.
- macOS: the password is also marked as transient (`org.nspasteboard.TransientType`), so clipboard
  managers do not keep it.

### Windows

- The system libraries for the dark title bar and controls (`dwmapi.dll`, `uxtheme.dll`) are loaded
  from `System32` only. A DLL with the same name next to the portable EXE, for example in the
  Downloads folder, is no longer loaded.

### Build and release

- All GitHub Actions are pinned to full commit SHAs. The checkout no longer keeps the GitHub token.
- The release workflow accepts only tags of the form `vX.Y.Z`. Only the step that creates the
  release can write to the repository, and each build gets only the secrets it needs.
- `set-github-secrets.ps1` passes the secrets through stdin instead of the command line, where
  other processes could briefly see them.

## 1.4.1 – 2026-11-29

### macOS

- Larger password display: 30 pt instead of 20 pt, up to four lines instead of one strongly
  shrunk line, more padding.

## 1.4.0 – 2026-11-28

Dark mode.

### Windows

- Theme choice "System", "Light" or "Dark" at the bottom of the window. "System" follows the
  Windows setting, also when it changes while PWGen is running.
- Dark title bar, check boxes, lists and number field through the Windows dark mode themes;
  subtle frames around the groups.
- Strength and status colours with good contrast in both themes.

### macOS

- The same theme choice. Strength colours use system colours.

## 1.3.0 – 2026-11-28

First release on GitHub, now also for macOS.

### macOS

- New native SwiftUI app with the same features as on Windows, for macOS 13 or newer, universal
  (Apple silicon and Intel).
- DMG for drag & drop installation with its own window layout, PKG for MDM and silent
  installation, and a ZIP.
- Settings in `UserDefaults`, centrally managed with a configuration profile; sample profile
  `mac/PWGen-Defaults.mobileconfig`.
- Quitting PWGen clears a password that is still waiting to be cleared from the clipboard.

### Build and release

- GitHub Actions build Windows (EXE and MSI, signed) and macOS (DMG, PKG, ZIP).
- A tag `v*` creates a draft release with all files and `SHA256SUMS.txt`.

## 1.0 – 1.2 – 2026-11-28

Windows versions before the GitHub repository, built locally.

- Portable EXE: random passwords with selectable character sets and length, copied to the
  clipboard with one click.
- Option "Only characters identical on German and US keyboards".
- MSI installer for software distribution (per machine, x64, major upgrade).
- Code signing with a free self-signed certificate; name PWGen, Copyright René Leitner.
- Program icon and UI languages English, German, French, Spanish, Chinese and Japanese.
