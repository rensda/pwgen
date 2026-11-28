$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$src = Join-Path $PSScriptRoot "PWGen.cs"
$ico = Join-Path $PSScriptRoot "PWGen.ico"
$out = Join-Path $PSScriptRoot "PWGen.exe"
if (-not (Test-Path $ico)) { & (Join-Path $PSScriptRoot "make-icon.ps1") }
& $csc /nologo /target:winexe /optimize+ /codepage:65001 /out:$out /win32icon:$ico "/resource:$ico,PWGen.ico" /r:System.Windows.Forms.dll /r:System.Drawing.dll $src
