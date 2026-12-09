param([string]$Match = "ZCCAD", [int]$Max = 260)
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
$targets = @()
foreach ($w in $wins) {
  if ($w.Current.Name -match $Match) { $targets += $w }
}
Write-Output ("windows matching: {0}" -f $targets.Count)
$interesting = @("Button","Edit","TabItem","ComboBox","CheckBox","RadioButton","ListItem","Pane")
foreach ($target in $targets) {
  Write-Output ("=== WINDOW class={0} name={1} pid={2}" -f $target.Current.ClassName, $target.Current.Name, $target.Current.ProcessId)
  $all = $target.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
  Write-Output ("descendants: {0}" -f $all.Count)
  $count = 0
  foreach ($el in $all) {
    if ($count -ge $Max) { break }
    $ct = $el.Current.ControlType.ProgrammaticName -replace "ControlType\.", ""
    $nm = $el.Current.Name; $aid = $el.Current.AutomationId
    if (($interesting -contains $ct) -or ($nm -match "get path|file output|Import")) {
      $r = $el.Current.BoundingRectangle
      Write-Output ("{0}|{1}|aid={2}|rect={3},{4},{5}x{6}|off={7}" -f $ct, $nm, $aid, [int]$r.X, [int]$r.Y, [int]$r.Width, [int]$r.Height, $el.Current.IsOffscreen)
      $count++
    }
  }
  Write-Output "shown=$count"
}
