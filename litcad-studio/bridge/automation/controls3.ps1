param([string]$Match = "ZCCAD")
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
$target = $null
foreach ($w in $wins) { if ($w.Current.Name -match $Match) { $target = $w; break } }
if (-not $target) { Write-Output "NOT FOUND"; exit 1 }
$all = $target.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
Write-Output ("descendants={0}" -f $all.Count)
foreach ($el in $all) {
  $ct = $el.Current.ControlType.ProgrammaticName -replace "ControlType\.", ""
  $nm = $el.Current.Name; $aid = $el.Current.AutomationId
  if ($nm.Length -gt 60) { continue }
  $r = $el.Current.BoundingRectangle
  $isBox = ($r.Height -le 28 -and $r.Width -ge 28 -and $r.X -ge 1390)
  if ($nm -or $isBox) {
    Write-Output ("{0}|{1}|aid={2}|rect={3},{4},{5}x{6}" -f $ct, $nm, $aid, [int]$r.X, [int]$r.Y, [int]$r.Width, [int]$r.Height)
  }
}
