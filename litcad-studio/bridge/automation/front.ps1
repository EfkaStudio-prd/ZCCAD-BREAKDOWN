param([string]$Out = "C:\Users\Pongo\AppData\Local\Temp\zccad-auto\screenX.png", [string]$Match = "ZCCAD")
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
using System.Text;
public static class FG2 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int n);
  [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
  [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool f);
  [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder sb, int max);
  public static string Title(IntPtr h) { var sb = new StringBuilder(512); GetWindowText(h, sb, 512); return sb.ToString(); }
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
$done = $false
foreach ($w in $wins) {
  if ($w.Current.Name -match $Match) {
    $h = [IntPtr]$w.Current.NativeWindowHandle
    [FG2]::ShowWindow($h, 9) | Out-Null
    [FG2]::ShowWindow($h, 5) | Out-Null
    $ok = [FG2]::Activate($h)
    Start-Sleep -Milliseconds 800
    $fgTitle = [FG2]::Title([FG2]::GetForegroundWindow())
    Write-Output ("activate={0} foreground=`"{1}`"" -f $ok, $fgTitle)
    $done = $true
    break
  }
}
if (-not $done) { Write-Output "ZCCAD window not found" }
$b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
$bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen($b.X, $b.Y, 0, 0, $b.Size)
$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()
Write-Output "saved $Out"
