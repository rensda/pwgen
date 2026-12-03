# PWGen – Password Generator

A free, open-source password generator for IT admins, for **Windows and macOS**. One click creates a random
password and copies it to the clipboard. The option that matters most in daily admin work:
**only characters that sit on the same key on German (QWERTZ) and US (QWERTY) keyboards**, so a
password still works in the BIOS, on a console, over RDP or at the first logon with the wrong
keyboard layout.

- Windows 10/11 (MSI for software distribution, or a portable EXE) and macOS 13 or newer
  (universal DMG/PKG, Apple silicon and Intel)
- UI languages: English, Deutsch, Français, Español, 中文, 日本語
- No network access, no telemetry, no account. PWGen never stores a generated password.

## Features

- **Secure randomness**
  - Windows: `RNGCryptoServiceProvider`; macOS: `SystemRandomNumberGenerator`.
  - Rejection sampling (no modulo bias) and a Fisher–Yates shuffle.
  - Every selected character set appears at least once.
- **Character sets:** uppercase, lowercase, digits, symbols, plus your own characters. "Exclude
  look-alike characters" removes `0 O 1 l I |`, the backtick and both quotes.
- **Keyboard-layout safe** (on by default): only `a–x`, `A–X` (no Y/Z), `0–9` and `! $ % , .`.
  This also filters your own characters.
- **Length** 4 to 128 characters (default 20), with a slider and a number field.
- **Strength meter:** entropy in bits, the size of the character pool, and a rating from "Weak" to
  "Very strong".
- **Clipboard**
  - "Generate & Copy" in one step.
  - Clears the clipboard after 30 seconds (on by default), but only if it still holds the password
    PWGen copied, so your own later copies stay untouched.
  - Windows (1.4.2): the password stays out of the clipboard history (Win+V) and is not synced to
    other devices through the cloud clipboard.
  - macOS: marked as concealed and transient (`org.nspasteboard.ConcealedType` and `TransientType`),
    so clipboard managers do not record it. Quitting PWGen clears a pending password.
- **Dark mode** (1.4): "System", "Light" or "Dark". "System" follows the Windows or macOS setting,
  also while PWGen is running. On the Mac, language and appearance are under PWGen → Settings… (⌘,).
- **Native look:** Windows 11 style on Windows (cards, switches, rounded buttons), the usual Mac
  grouped list with a toolbar on macOS.
- **Remembers your settings:** language, theme, length and all options.
- **Ready for central management:** default settings via an INI file next to the EXE (Windows), or a
  configuration profile through MDM (macOS). See [Central settings](#central-settings).

### Keyboard shortcuts

| Action | Windows | macOS |
|--------|---------|-------|
| Generate & Copy | Enter | Return |
| Regenerate | F5 | ⌘R |
| Copy | Ctrl+C | ⇧⌘C |

## Install

**Download:** [latest release](https://github.com/rensda/pwgen/releases/latest)

Every release provides:

| File | What it is |
|------|------------|
| `PWGen-<version>-x64.msi` | Windows installer for software distribution. Installs to `C:\Program Files\PWGen` with a Start menu shortcut. |
| `PWGen-<version>-portable.exe` | Windows, portable: start it from anywhere, also a USB stick. |
| `PWGen-<version>.dmg` | macOS disk image: drag PWGen to Applications. |
| `PWGen-<version>.pkg` | macOS installer package for MDM or a silent installation, always to `/Applications`. |
| `PWGen-<version>-macOS.zip` | macOS, the app on its own. |
| `SHA256SUMS.txt` | Checksums of all files. |

### Windows

Silent installation, for example through software distribution or GPO:

```powershell
msiexec /i PWGen-1.5.0-x64.msi /qn
```

- The MSI is a per-machine x64 package and needs administrator rights.
- A newer version replaces the old one (major upgrade). An older version refuses to install over a
  newer one.
- Uninstall through "Apps & features", or with `msiexec /x PWGen-1.5.0-x64.msi /qn`.

**Code signing:** EXE and MSI are signed with a self-signed certificate (`CN=René Leitner`) and
carry a timestamp. Windows only trusts it after you distribute the public certificate
[`PWGen-CodeSigning.cer`](PWGen-CodeSigning.cer), for example by GPO:

- Computer Configuration → Policies → Windows Settings → Security Settings → Public Key Policies
  → **Trusted Root Certification Authorities**, and
- the same place → **Trusted Publishers**.

Without it, SmartScreen warns about an unknown publisher on the first start ("More info" → "Run
anyway"), and `Get-AuthenticodeSignature` shows `UnknownError` instead of `Valid`.

### macOS

The app is ad-hoc signed only: **it is neither signed with an Apple Developer ID nor notarized.**

- **DMG:** open it and drag PWGen to Applications. On the first start macOS refuses to open it.
  Right-click PWGen → Open → Open, or go to System Settings → Privacy & Security and click "Open
  Anyway". This is needed once per version.
- **PKG through MDM** (Jamf, Intune, Kandji, Mosyle …): installs to `/Applications` without
  a Gatekeeper prompt.

## Verify a download

Compare the SHA-256 of a file with its line in `SHA256SUMS.txt`:

```powershell
Get-FileHash .\PWGen-1.5.0-x64.msi -Algorithm SHA256
```

```sh
shasum -a 256 PWGen-1.5.0.dmg
```

On Windows, also check the signature:

```powershell
Get-AuthenticodeSignature .\PWGen-1.5.0-x64.msi | Format-List Status, SignerCertificate, TimeStamperCertificate
```

## Central settings

### Windows: INI file

PWGen stores its settings in `PWGen.ini`:

- **Portable:** next to `PWGen.exe`. If that folder is read-only (for example a write-protected USB
  stick), PWGen runs without saving.
- **Installed** (under Program Files): in `%APPDATA%\PWGen\PWGen.ini`, per user.
- **Admin defaults:** a `PWGen.ini` next to the installed `PWGen.exe` is used as long as the user
  has no own settings yet.

```ini
Language=de
Theme=system
Length=20
Upper=1
Lower=1
Digits=1
Symbols=1
ExcludeAmbiguous=0
LayoutSafe=1
UseCustom=0
Custom=
AutoClear=1
```

| Key | Values |
|-----|--------|
| `Language` | `en`, `de`, `fr`, `es`, `zh`, `ja` |
| `Theme` | `system`, `light`, `dark` |
| `Length` | 4 to 128 |
| `Upper`, `Lower`, `Digits`, `Symbols`, `ExcludeAmbiguous`, `LayoutSafe`, `UseCustom`, `AutoClear` | `1` (on) or `0` (off) |
| `Custom` | your own characters |

Unknown keys are ignored. Values outside the range are limited to it.

### macOS: configuration profile

PWGen reads its settings from the domain `com.reneleitner.pwgen`. The sample profile
[`mac/PWGen-Defaults.mobileconfig`](mac/PWGen-Defaults.mobileconfig) enforces "keyboard-layout safe",
length 20 and clearing the clipboard; remove what you do not need. It uses the same keys as the INI
file above (`true`/`false` instead of `1`/`0`). A user can change an enforced value in the app, but
the next start brings back the default from the profile.

## Privacy and security

- PWGen does not connect to any network and has no update check.
- A generated password exists only in memory and, when you copy it, in the clipboard. The settings
  file never contains a password; it holds at most your own characters.
- Release files are built by GitHub Actions from a tagged commit. The workflows pin all actions to
  full commit SHAs and give write access only to the step that creates the release.
- **Weekly security review:** every Monday, and on every push and pull request, CodeQL checks the
  C# code, the Swift code and the workflows (query set `security-extended`). Findings appear under
  Security → Code scanning.
- **Dependabot** checks the GitHub Actions every Monday and opens a pull request for new versions
  and security fixes. PWGen has no other dependencies: the Windows app uses only the .NET
  Framework, the macOS app only Apple's SDKs.
- Secret scanning with push protection blocks a push that contains a known kind of key or token.
- How to report a vulnerability: [SECURITY.md](SECURITY.md).

## Building

### Windows

Needs nothing but Windows: the C# compiler of the .NET Framework 4.x (`csc.exe`) is part of Windows.

```powershell
.\build.ps1                       # PWGen.exe
.\build-msi.ps1                   # EXE + MSI (dist\), signed with the PWGen certificate
.\build-msi.ps1 -NoSign           # unsigned
```

- `new-cert.ps1` creates the self-signed code-signing certificate once (in
  `Cert:\CurrentUser\My`, no administrator rights) and exports `PWGen-CodeSigning.cer`.
- `set-github-secrets.ps1` stores the certificate as the secrets `WINDOWS_CERT_PFX` and
  `WINDOWS_CERT_PASSWORD` for the Windows build on GitHub. The PFX password is random and is never
  shown. If the execution policy blocks the script:
  `powershell -ExecutionPolicy Bypass -File .\set-github-secrets.ps1`
- `make-icon.ps1` creates `PWGen.ico` and `mac/PWGen.icns`.

### macOS

Needs Xcode Command Line Tools (`xcode-select --install`).

```sh
cd mac
./build-mac.sh                    # ad-hoc signed: dist/PWGen-<version>.dmg, .pkg, -macOS.zip
SKIP_DMG_LAYOUT=1 ./build-mac.sh  # without Finder window layout (headless)
```

With an Apple Developer ID, set `SIGN_ID`, `INSTALLER_SIGN_ID` and `NOTARY_PROFILE` to sign and
notarize; details are in the header of `build-mac.sh`.

### Releasing (maintainers)

The workflows in `.github/workflows/`:

- `build-windows.yml` builds EXE and MSI on every push to `main` that changes the Windows version,
  signed if the certificate secrets exist.
- `build-mac.yml` builds DMG, PKG and ZIP on every push that changes `mac/`.
- `release.yml` builds both platforms for a tag and creates a **draft** release.
- `codeql.yml` is the weekly security review (C#, Swift, workflows).
- `.github/dependabot.yml` proposes weekly updates for the GitHub Actions. Merge them only when
  the builds of the pull request are green.

Steps:

1. Set the version in `PWGen.cs` (`AssemblyVersion` and `AssemblyFileVersion`) and in
   `mac/build-mac.sh` (`VERSION`).
2. Add the section `## <version> – <date>` to [CHANGELOG.md](CHANGELOG.md). It becomes the
   release notes.
3. Commit and push to `main`, then tag and push the tag:
   ```powershell
   git tag v1.4.3
   git push origin v1.4.3
   ```
   `release.yml` refuses to run if the tag is not `vX.Y.Z`, if it differs from the versions in
   `PWGen.cs` and `build-mac.sh`, or if the CHANGELOG section is missing.
4. Check the draft on GitHub under Releases and publish it.

Actions → Release → "Run workflow" with an existing tag rebuilds a release and replaces its files,
for example after storing a new certificate.

## Licence

Copyright © 2026 René Leitner

Licensed under either of

- Apache License, Version 2.0 ([LICENSE-APACHE](LICENSE-APACHE))
- MIT license ([LICENSE-MIT](LICENSE-MIT))

at your option.

Unless you explicitly state otherwise, any contribution you submit for inclusion in PWGen is
licensed as above, without any additional terms or conditions.
