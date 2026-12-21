# PreToolUse hook (Edit|Write): file locks for parallel work.
# While a parallel run is on (agent-locks.json exists in the main folder), a task branch may edit only the files
# locked for it, and nobody may edit a file that a running task holds. Git-ignored files (Logs/, Temp/) are free:
# they never reach a commit. Exit 2 = blocked, and the message goes back to the agent.
$data = [Console]::In.ReadToEnd() | ConvertFrom-Json
$file = [IO.Path]::GetFullPath([string]$data.tool_input.file_path)

function Write-Agent([string]$Text) { [Console]::Error.WriteLine($Text) }

# Which Git folder is the file in? (Walk up to a folder that exists: the file may be new.)
$dir = Split-Path $file -Parent
while ($dir -and -not (Test-Path -LiteralPath $dir)) { $dir = Split-Path $dir -Parent }
if (-not $dir) { exit 0 }
$top = git -C $dir rev-parse --show-toplevel 2>$null
if (-not $top) { exit 0 }                                     # not in a Git repository

# The main folder: every worktree shares its .git, so the lock file there is the same for all of them.
$common = git -C $dir rev-parse --path-format=absolute --git-common-dir 2>$null
$main = Split-Path $common -Parent
$lockFile = Join-Path $main 'agent-locks.json'
if (-not (Test-Path -LiteralPath $lockFile)) { exit 0 }      # no parallel run going on

$topFull = [IO.Path]::GetFullPath($top).TrimEnd('\', '/')
$rel = ($file.Substring($topFull.Length).TrimStart('\', '/')) -replace '\\', '/'
if ($rel -eq 'agent-locks.json') { exit 0 }                    # the manager's own file
git -C $topFull check-ignore -q -- $rel 2>$null
if ($LASTEXITCODE -eq 0) { exit 0 }                            # ignored: Logs/, Temp/, Library/ ...

$branch = git -C $dir branch --show-current 2>$null
try { $tasks = (Get-Content -LiteralPath $lockFile -Raw | ConvertFrom-Json).tasks } catch {
    Write-Agent "Blocked by the file locks: agent-locks.json isn't valid JSON. Tell the manager."
    exit 2
}

function Get-Files($Value) {
    # A task's value is {"files": [...]} or just the list.
    if ($Value -is [array] -or $Value -is [string]) { return @($Value) }
    return @($Value.files)
}
function Test-Holds($List, [string]$Path) {
    foreach ($p in $List) {
        $p = ([string]$p) -replace '\\', '/'
        if ($Path -eq $p) { return $true }
        if ($p.EndsWith('/') -and $Path.StartsWith($p, [StringComparison]::OrdinalIgnoreCase)) { return $true }
    }
    return $false
}

$owner = $null
foreach ($t in $tasks.PSObject.Properties) {
    if (Test-Holds (Get-Files $t.Value) $rel) { $owner = $t.Name; break }
}
# A .meta file goes with its asset.
if (-not $owner -and $rel.EndsWith('.meta')) {
    $asset = $rel.Substring(0, $rel.Length - 5)
    foreach ($t in $tasks.PSObject.Properties) {
        if (Test-Holds (Get-Files $t.Value) $asset) { $owner = $t.Name; break }
    }
}

if ($branch -like 'task/*') {
    if ($owner -eq $branch) { exit 0 }
    if ($owner) {
        Write-Agent "Blocked by the file locks: $rel is locked by $owner, which is running at the same time. Don't edit it. Stop and tell the manager."
    } else {
        Write-Agent "Blocked by the file locks: $rel isn't locked for $branch. A task edits only its own files. Stop and tell the manager which file you need, and why."
    }
    exit 2
}
if ($owner) {
    Write-Agent "Blocked by the file locks: $rel is locked by $owner while that task runs in its worktree. Wait until its pull request is merged."
    exit 2
}
exit 0
