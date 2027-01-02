# PostToolUse hook (Edit|Write): after the agent edits a C# file, recompile in that folder's Unity Editor.
# Compile errors go straight back to the agent (exit 2), so it fixes them before it moves on.
# Lesson 8 change: a file in a worktree is compiled in that worktree's own Editor (--project-path).
# No Editor open on that worktree yet? Nothing to do: the worker compiles when its Editor is ready.
. "$PSScriptRoot\unity-common.ps1"
$data = [Console]::In.ReadToEnd() | ConvertFrom-Json
$file = [string]$data.tool_input.file_path
if (-not $file.EndsWith('.cs')) { exit 0 }
$folder = Get-FolderOf $file
if (-not $folder) { exit 0 }
$main = [IO.Path]::GetFullPath((Get-ProjectDir $data)).TrimEnd('\')
$inMain = $folder -eq $main
Set-Location $folder

$result = Wait-Compile -ProjectPath $folder
if ($null -eq $result) {
    if (-not $inMain) { exit 0 }
    Write-Agent 'Compile check skipped: the Unity Editor did not answer. Is the project open, with no dialog showing?'
    exit 1
}
if ($result.compilationFailed) {
    Write-Agent (@("Your edit to $([IO.Path]::GetFileName($file)) doesn't compile. Fix these errors before anything else:") +
        @($result.errors | Select-Object -First 8))
    exit 2
}
exit 0
