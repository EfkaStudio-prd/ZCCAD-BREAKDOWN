param(
  [Parameter(Mandatory=$true)][string]$Action,
  [int]$X = 0, [int]$Y = 0, [int]$X2 = 0, [int]$Y2 = 0, [string]$Text = "", [int]$WaitMs = 700
)
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Mouse {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
}
"@
function ClickAt([int]$x, [int]$y) {
  [Mouse]::SetCursorPos($x, $y) | Out-Null
  Start-Sleep -Milliseconds 150
  [Mouse]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
  Start-Sleep -Milliseconds 70
  [Mouse]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
  Start-Sleep -Milliseconds 250
}
$ws = New-Object -ComObject WScript.Shell
switch ($Action) {
  "click" {
    ClickAt $X $Y
    Write-Output "clicked $X,$Y"
  }
  "type" {
    Set-Clipboard -Value $Text
    $ws.SendKeys("^a")
    Start-Sleep -Milliseconds 120
    $ws.SendKeys("^v")
    Start-Sleep -Milliseconds 150
    Write-Output "typed: $Text"
  }
  "setbox" {
    ClickAt $X $Y
    Set-Clipboard -Value $Text
    $ws.SendKeys("^a")
    Start-Sleep -Milliseconds 120
    $ws.SendKeys("^v")
    Start-Sleep -Milliseconds 150
    $ws.SendKeys("{TAB}")
    Start-Sleep -Milliseconds 200
    Write-Output "setbox $X,$Y = $Text"
  }
  "key" {
    $ws.SendKeys($Text)
    Write-Output "key: $Text"
  }
  "paste" {
    Set-Clipboard -Value $Text
    $ws.SendKeys("^v")
    Start-Sleep -Milliseconds 150
    Write-Output "pasted: $Text"
  }
  "drag" {
    [Mouse]::SetCursorPos($X, $Y) | Out-Null
    Start-Sleep -Milliseconds 150
    [Mouse]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 120
    [Mouse]::SetCursorPos($X2, $Y2) | Out-Null
    Start-Sleep -Milliseconds 350
    [Mouse]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 250
    Write-Output "dragged $X,$Y -> $X2,$Y2"
  }
}
Start-Sleep -Milliseconds $WaitMs
