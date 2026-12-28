$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root 'dist'
$target = Join-Path $dist 'RetroRpg.Game.exe'
$desktop = [Environment]::GetFolderPath('Desktop')
$run = Join-Path $root ('qa/desktop-' + (Get-Date -Format yyyyMMdd-HHmmss-fff))
$stage = Join-Path $run 'bin'
$backup = Join-Path $run 'previous'
$files = 'RetroRpg.Game.exe','RetroRpg.Game.dll','RetroRpg.Core.dll','RetroRpg.Game.pdb','RetroRpg.Core.pdb','RetroRpg.Game.deps.json','RetroRpg.Game.runtimeconfig.json'
$lock = [Threading.Mutex]::new($false,'Local\RetroRpgDesktopUpdate')
if (!$lock.WaitOne(0)) { throw 'Another desktop update is running.' }
Push-Location $root
try {
    New-Item -ItemType Directory -Path $backup -Force | Out-Null
    dotnet build src/RetroRpg.Game -c Release -o $stage -v q
    if ($LASTEXITCODE) { throw 'Build failed' }
    foreach ($file in $files) {
        if (!(Test-Path -LiteralPath (Join-Path $stage $file) -PathType Leaf)) { throw "Missing $file" }
    }
    foreach ($mode in 'slate-mines','wounds') {
        $folder = Join-Path $run $mode
        $proc = Start-Process (Join-Path $stage 'RetroRpg.Game.exe') -ArgumentList "--$mode `"$folder`"" -WindowStyle Hidden -Wait -PassThru
        $logs = Get-ChildItem -LiteralPath $folder -Filter '*.log' | Where-Object Length -gt 0
        $count = @(Get-ChildItem -LiteralPath $folder -Filter '*.png').Count
        if ($proc.ExitCode -ne 0 -or $logs -or !$count) { throw "Check failed: $folder" }
        Write-Output "$mode OK ($count PNG)"
    }
    if (Get-Process RetroRpg.Game -ErrorAction SilentlyContinue | Where-Object Path -eq $target) { throw 'Close Kader Yolları before updating.' }
    New-Item -ItemType Directory -Path $dist -Force | Out-Null
    $shell = New-Object -ComObject WScript.Shell
    $links = @('Kader Yolları.lnk','Kader Yolları - Güncel Test.lnk','Kader Yolları - Savaş V2.lnk')
    foreach ($name in $links) {
        $path = Join-Path $desktop $name
        if (Test-Path -LiteralPath $path) { Copy-Item -LiteralPath $path -Destination $backup }
    }
    foreach ($file in $files) {
        $path = Join-Path $dist $file
        if (Test-Path -LiteralPath $path) { Copy-Item -LiteralPath $path -Destination $backup }
    }
    try {
        foreach ($file in $files) {
            $source = Join-Path $stage $file
            Copy-Item -LiteralPath $source -Destination $dist -Force
            if ((Get-FileHash -LiteralPath $source).Hash -ne (Get-FileHash -LiteralPath (Join-Path $dist $file)).Hash) { throw "Mismatch: $file" }
        }
        foreach ($name in $links) {
            $path = Join-Path $desktop $name
            if ($name -ne $links[0] -and !(Test-Path -LiteralPath $path)) { continue }
            $link = $shell.CreateShortcut($path)
            $link.TargetPath = $target
            $link.WorkingDirectory = Split-Path -Parent $root
            $link.Arguments = '--oyna "' + (Join-Path $root 'qa\oyuncu-testi') + '"'
            $link.Save()
            $saved = $shell.CreateShortcut($path)
            if ($saved.TargetPath -ne $target -or $saved.Arguments -ne $link.Arguments) { throw "Shortcut mismatch: $name" }
        }
    } catch {
        foreach ($item in Get-ChildItem -LiteralPath $backup -File) {
            $dest = if ($item.Extension -eq '.lnk') { $desktop } else { $dist }
            Copy-Item -LiteralPath $item.FullName -Destination $dest -Force
        }
        throw
    }
    Write-Output "Updated $target"
    Write-Output "Backup: $backup"
} finally {
    Pop-Location
    $lock.ReleaseMutex()
    $lock.Dispose()
}
