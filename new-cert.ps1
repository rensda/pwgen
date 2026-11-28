<#
  Erstellt (einmalig) ein selbst ausgestelltes Code-Signing-Zertifikat für PWGen
  im Benutzerspeicher (Cert:\CurrentUser\My) und exportiert den öffentlichen Teil
  als PWGen-CodeSigning.cer zum Verteilen per GPO.
  Keine Adminrechte nötig.
#>
$ErrorActionPreference = 'Stop'
$subject = 'CN=René Leitner'
$friendly = 'PWGen Code Signing'

$cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert |
    Where-Object { $_.FriendlyName -eq $friendly -and $_.NotAfter -gt (Get-Date) } |
    Sort-Object NotAfter -Descending | Select-Object -First 1

if ($cert) {
    Write-Host "Vorhandenes Zertifikat wird verwendet: $($cert.Thumbprint)"
} else {
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject $subject `
        -FriendlyName $friendly -CertStoreLocation Cert:\CurrentUser\My `
        -KeyAlgorithm RSA -KeyLength 3072 -HashAlgorithm SHA256 `
        -KeyExportPolicy Exportable -NotAfter (Get-Date).AddYears(5)
    Write-Host "Neues Zertifikat erstellt: $($cert.Thumbprint)"
}

$cer = Join-Path $PSScriptRoot 'PWGen-CodeSigning.cer'
Export-Certificate -Cert $cert -FilePath $cer -Type CERT | Out-Null
Write-Host "Öffentliches Zertifikat exportiert: $cer"
Write-Host "Gültig bis: $($cert.NotAfter)"
