$procs = Get-Process | Where-Object { $_.MainWindowTitle -match 'ZCCAD' }
foreach ($p in $procs) {
  Write-Output ("stopping pid={0} title={1}" -f $p.Id, $p.MainWindowTitle)
  Stop-Process -Id $p.Id -Force
}
Start-Sleep -Seconds 2
$exe = "C:\Users\Pongo\Downloads\3D Print Software S528\3D Print Software S528\S528\3D Print Software S528.exe"
if (-not (Test-Path $exe)) {
  $exe = Get-ChildItem "C:\Users\Pongo\Downloads\3D Print Software S528\3D Print Software S528\S528\*.exe" | Select-Object -First 1 -ExpandProperty FullName
}
Write-Output "starting: $exe"
$p2 = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -PassThru
Write-Output ("started pid={0}" -f $p2.Id)
