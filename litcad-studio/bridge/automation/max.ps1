param([string]$Match = "ZCCAD", [string]$Out = "")
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class W32 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int n);
  [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
  [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool f);
  [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
  public static bool Activate(IntPtr hWnd) {
    IntPtr fg = GetForegroundWindow();
    uint pid; uint fgTid = GetWindowThreadProcessId(fg, out pid);
    uint myTid = GetCurrentThreadId();
    bool att = false;
    if (fgTid != myTid) att = AttachThreadInput(myTid, fgTid, true);
    bool ok = SetForegroundWindow(hWnd);
    BringWindowToTop(hWnd);
    if (att) AttachThreadInput(myTid, fgTid, false);
    return ok;
  }
}
"@
$root = [System.Windows.Automation.AutomationElement]::RootElement
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
foreach ($w in $wins) {
  if ($w.Current.Name -match $Match) {
    $h = [IntPtr]$w.Current.NativeWindowHandle
    [W32]::ShowWindow($h, 3) | Out-Null
    Write-Output ("maximized ok={0}" -f [W32]::Activate($h))
    break
  }
}
Start-Sleep -Milliseconds 900
if ($Out) {
  Add-Type -AssemblyName System.Windows.Forms
  Add-Type -AssemblyName System.Drawing
  $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
  $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen($b.X, $b.Y, 0, 0, $b.Size)
  $bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
  Write-Output "saved $Out"
}
