<#
  PWGen – hinterlegt das Code-Signing-Zertifikat als GitHub-Secrets für den Windows-Build.
  Copyright © 2026 René Leitner

  - exportiert Zertifikat + privaten Schlüssel in eine temporäre .pfx-Datei
  - schützt sie mit einem zufälligen Passwort (wird nirgends angezeigt oder gespeichert)
  - lädt beides als verschlüsselte Secrets nach GitHub und löscht die Datei wieder

  Aufruf: .\set-github-secrets.ps1   (auch erneut nach einem neuen Zertifikat)
#>
param(
    [string]$Repo = 'rensda/pwgen',
    [string]$Thumbprint = ''
)
$ErrorActionPreference = 'Stop'

# GitHub-CLI finden (auch in Fenstern, die vor der Installation geöffnet wurden)
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    $env:Path += ';C:\Program Files\GitHub CLI'
    if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { throw 'GitHub-CLI (gh) nicht gefunden.' }
}

# Zertifikat suchen
if ($Thumbprint) {
    $cert = Get-Item "Cert:\CurrentUser\My\$Thumbprint"
} else {
    $cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert |
        Where-Object { $_.FriendlyName -eq 'PWGen Code Signing' -and $_.NotAfter -gt (Get-Date) -and $_.HasPrivateKey } |
        Sort-Object NotAfter -Descending | Select-Object -First 1
}
if (-not $cert) { throw 'Kein PWGen-Code-Signing-Zertifikat mit privatem Schlüssel gefunden.' }
Write-Host "Zertifikat: $($cert.Subject)  ($($cert.Thumbprint)), gültig bis $($cert.NotAfter.ToString('d'))"

# Zufälliges Passwort
$bytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$plain = [Convert]::ToBase64String($bytes)
$secure = ConvertTo-SecureString $plain -AsPlainText -Force

$pfx = Join-Path $env:TEMP ("pwgen-" + [guid]::NewGuid().ToString() + ".pfx")
try {
    Export-PfxCertificate -Cert $cert -FilePath $pfx -Password $secure | Out-Null
    $b64 = [Convert]::ToBase64String([IO.File]::ReadAllBytes($pfx))

    Write-Host "Lade WINDOWS_CERT_PFX nach $Repo ..."
    # Werte über stdin übergeben, nicht als Argument (sonst in der Prozessliste sichtbar)
    $b64 | gh secret set WINDOWS_CERT_PFX -R $Repo
    if ($LASTEXITCODE -ne 0) { throw 'Hochladen von WINDOWS_CERT_PFX fehlgeschlagen.' }

    Write-Host "Lade WINDOWS_CERT_PASSWORD nach $Repo ..."
    $plain | gh secret set WINDOWS_CERT_PASSWORD -R $Repo
    if ($LASTEXITCODE -ne 0) { throw 'Hochladen von WINDOWS_CERT_PASSWORD fehlgeschlagen.' }
}
finally {
    if (Test-Path $pfx) { Remove-Item $pfx -Force }
    $plain = $null; $b64 = $null
}

Write-Host ''
gh secret list -R $Repo
Write-Host ''
Write-Host 'Fertig - die Secrets sind hinterlegt.' -ForegroundColor Green
