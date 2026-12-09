param([string]$Match = "ZCCAD")
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Win32 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
}
"@
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
foreach ($w in $wins) {
  if ($w.Current.Name -match $Match) {
    $h = [IntPtr]$w.Current.NativeWindowHandle
    Write-Output ("found hwnd={0} name={1}" -f $h, $w.Current.Name)
    if ([Win32]::IsIconic($h)) { [Win32]::ShowWindow($h, 9) | Out-Null }  # SW_RESTORE
    [Win32]::ShowWindow($h, 5) | Out-Null  # SW_SHOW
    $ok = [Win32]::SetForegroundWindow($h)
    Write-Output "SetForegroundWindow=$ok"
    try { $w.SetFocus(); Write-Output "SetFocus ok" } catch { Write-Output "SetFocus fail: $($_.Exception.Message)" }
    break
  }
}
Start-Sleep -Milliseconds 1000
