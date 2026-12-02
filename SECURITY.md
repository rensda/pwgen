# Security policy

## Supported versions

Only the latest release of PWGen gets security fixes. Please update first and check that the
problem is still there: [latest release](https://github.com/rensda/pwgen/releases/latest).

## Reporting a vulnerability

Please report vulnerabilities **privately**, not as a public issue:

1. Open the [Security tab](https://github.com/rensda/pwgen/security) of the repository.
2. Choose **Report a vulnerability** and describe the problem: affected version and platform, what
   an attacker needs, the steps to reproduce it and what it leads to.

Only you and the maintainer see the report. There is no e-mail address for security reports.

PWGen is a one-person project. I answer on a best-effort basis and cannot promise a fixed response
or fix time.

## What is in scope

- The PWGen application on Windows and macOS: password generation, clipboard handling, settings.
- The installers (MSI, DMG, PKG) and the release process: whether a download comes from this
  repository and its tagged commit.

Not in scope: a PC or Mac that is already compromised. Malware running as the same user can read
the clipboard and the screen.

## Honest limits

- The Windows files are signed with a self-signed certificate. Windows trusts it only after you
  distribute `PWGen-CodeSigning.cer` (see [Install](README.md#windows)).
- The macOS app is ad-hoc signed only, neither signed with an Apple Developer ID nor notarized.
- Clearing the clipboard after 30 seconds cannot reach copies that another program made before.
  PWGen asks Windows and clipboard managers not to keep the password; a program that ignores this
  request can still record it.
