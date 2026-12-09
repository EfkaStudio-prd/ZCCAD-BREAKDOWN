param([string]$TitleMatch = "ZCCAD")
$ws = New-Object -ComObject WScript.Shell
if ($ws.AppActivate($TitleMatch)) {
  Write-Output "activated: $TitleMatch"
} else {
  Write-Output "AppActivate failed for: $TitleMatch"
}
Start-Sleep -Milliseconds 900
