$csharp = @"
using System;
using System.Runtime.InteropServices;
public static class Win32 {
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
}
"@;

Add-Type -TypeDefinition $csharp -Language CSharp

$procs = Get-Process -Name 'LAST NA JUD' -ErrorAction SilentlyContinue
if(-not $procs){ Write-Output 'NO_PROCESS'; exit 0 }

$found = $false
$callback = [Win32+EnumWindowsProc]{ param($hWnd, $lParam)
    $procId = 0
    [Win32]::GetWindowThreadProcessId($hWnd, [ref]$procId) | Out-Null
    if($procs.Id -contains $procId){
        $vis = [Win32]::IsWindowVisible($hWnd)
        $isIconic = [Win32]::IsIconic($hWnd)
        Write-Output (("PID={0} Handle={1} Visible={2} Iconic={3}") -f $procId, $hWnd, $vis, $isIconic)
        if((-not $vis) -or $isIconic){ [Win32]::ShowWindowAsync($hWnd, 9) | Out-Null }
        [Win32]::SetForegroundWindow($hWnd) | Out-Null
        $found = $true
    }
    return $true
}

[Win32]::EnumWindows($callback, [IntPtr]::Zero) | Out-Null
if(-not $found){ Write-Output 'NO_WINDOWS_FOUND' } else { Write-Output 'ACTIVATED' }
