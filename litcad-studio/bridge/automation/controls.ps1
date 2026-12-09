param([string]$Match = "ZCCAD", [int]$Max = 350)
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
$target = $null
foreach ($w in $wins) {
  if ($w.Current.Name -match $Match -or $w.Current.ClassName -match "WindowsForms") {
    if ($w.Current.ClassName -match "WindowsForms") { $target = $w; break }
    if (-not $target) { $target = $w }
  }
}
if (-not $target) { Write-Output "WINDOW NOT FOUND"; exit 1 }
Write-Output ("TARGET class={0} name={1} pid={2}" -f $target.Current.ClassName, $target.Current.Name, $target.Current.ProcessId)
$interesting = @("Button","Edit","TabItem","ComboBox","CheckBox","RadioButton","ListItem","Text")
$count = 0
function Walk($el, $depth) {
  if ($script:count -ge $Max) { return }
  $ct = $el.Current.ControlType.ProgrammaticName -replace "ControlType\.", ""
  $nm = $el.Current.Name; $aid = $el.Current.AutomationId
  if ($interesting -contains $ct -or $nm -match "get path|file output|Import|view") {
    $r = $el.Current.BoundingRectangle
    Write-Output ("{0}|{1}|aid={2}|rect={3},{4},{5}x{6}" -f $ct, $nm, $aid, [int]$r.X, [int]$r.Y, [int]$r.Width, [int]$r.Height)
    $script:count++
  }
  $child = [System.Windows.Automation.TreeWalker]::ControlViewWalker.GetFirstChild($el)
  while ($child) {
    Walk $child ($depth + 1)
    $child = [System.Windows.Automation.TreeWalker]::ControlViewWalker.GetNextSibling($child)
  }
}
Walk $target 0
Write-Output "COUNT=$count"
