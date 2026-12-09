Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
foreach ($w in $wins) {
  $n = $w.Current.Name; $c = $w.Current.ClassName; $p = $w.Current.ProcessId
  if ($n -or $c) { Write-Output ("WIN pid={0} class={1} name={2}" -f $p, $c, $n) }
}
Get-Process | Where-Object { $_.ProcessName -match 'LitCAD|ZCCAD' } | ForEach-Object {
  Write-Output ("PROC {0} pid={1} title={2}" -f $_.ProcessName, $_.Id, $_.MainWindowTitle)
}
