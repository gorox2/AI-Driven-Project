# Shared by the hooks: talk to a Unity Editor through the Unity CLI.
# Lesson 8: every call can name the project folder, so a worktree's edits reach that worktree's own Editor.

function Invoke-Unity([string[]]$UnityArgs, [string]$ProjectPath = '') {
    # One Unity CLI command, parsed from its JSON output. $null if no Editor answered.
    # No folder given? Use the Git folder we're in, so the answer never comes from another folder's Editor.
    if ($UnityArgs.Count -gt 0 -and $UnityArgs[0] -eq 'command') {
        if (-not $ProjectPath) { $ProjectPath = git rev-parse --show-toplevel 2>$null }
        if ($ProjectPath) { $UnityArgs = @($UnityArgs) + @('--project-path', $ProjectPath) }
    }
    $out = & unity --format json --no-banner @UnityArgs 2>$null | Out-String
    try { $r = $out | ConvertFrom-Json } catch { return $null }
    if ($r -and -not $r.success -and ((@($r.errors) | ForEach-Object { [string]$_.message }) -join ' ') -match 'No Pipeline instance found') {
        return $null   # no Editor has this folder open
    }
    if ($ProjectPath -and $r -and $r.data -and $r.data.target -and $r.data.target.projectPath) {
        # Answered by another folder's Editor? Treat it as no answer.
        $want = [IO.Path]::GetFullPath($ProjectPath).TrimEnd('\')
        $got = [IO.Path]::GetFullPath([string]$r.data.target.projectPath).TrimEnd('\')
        if ($want -ne $got) { return $null }
    }
    return $r
}

function Wait-Compile([int]$Seconds = 90, [string]$ProjectPath = '') {
    # Asks the Editor to recompile, then waits until it's done. Unity briefly stops answering while it
    # reloads, so failed calls are retried. Returns the last recompile_status result, or $null.
    $first = Invoke-Unity @('command', 'script', 'recompile') $ProjectPath
    if ($null -eq $first) { return $null }   # no Editor answered: don't wait for one
    $deadline = (Get-Date).AddSeconds($Seconds)
    do {
        Start-Sleep -Milliseconds 800
        $r = Invoke-Unity @('command', 'script', 'recompile_status') $ProjectPath
        $status = if ($r) { $r.data.result.status } else { $null }
    } while ((Get-Date) -lt $deadline -and ($null -eq $status -or $status -in @('triggered', 'compiling')))
    if ($null -eq $status) { return $null }
    return $r.data.result
}

function Write-Agent([string[]]$Lines) {
    # stderr is what Claude Code passes back to the agent when a hook exits with code 2.
    foreach ($l in $Lines) { [Console]::Error.WriteLine($l) }
}

function Get-ProjectDir($HookInput) {
    if ($env:CLAUDE_PROJECT_DIR) { return $env:CLAUDE_PROJECT_DIR }
    return [string]$HookInput.cwd
}

function Get-FolderOf([string]$File) {
    # The Git folder (main folder or worktree) a file is in, or $null.
    $dir = Split-Path ([IO.Path]::GetFullPath($File)) -Parent
    while ($dir -and -not (Test-Path -LiteralPath $dir)) { $dir = Split-Path $dir -Parent }
    if (-not $dir) { return $null }
    $top = git -C $dir rev-parse --show-toplevel 2>$null
    if (-not $top) { return $null }
    return [IO.Path]::GetFullPath($top).TrimEnd('\')
}
