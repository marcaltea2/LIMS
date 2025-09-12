# Kill any running LIMS.exe
Get-Process LIMS -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "Stopping LIMS.exe (PID: $($_.Id))..."
    Stop-Process -Id $_.Id -Force
}

# Define paths
$projectPath = "C:\Program Files\Developments\LIMS2\LIMS"
$binPath = Join-Path $projectPath "bin"
$objPath = Join-Path $projectPath "obj"

# Remove bin and obj directories
if (Test-Path $binPath) {
    Write-Host "Removing bin folder..."
    Remove-Item -Recurse -Force $binPath
}

if (Test-Path $objPath) {
    Write-Host "Removing obj folder..."
    Remove-Item -Recurse -Force $objPath
}

Write-Host "Cleanup done. Rebuild the solution in Visual Studio."
