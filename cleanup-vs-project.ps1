Write-Host "=== Cleaning Visual Studio project for Git + Azure DevOps ===" -ForegroundColor Cyan
 
$gitignorePath = ".gitignore"
$gitignoreContent = @"
bin/
obj/
.vs/
"@
 
if (!(Test-Path $gitignorePath)) {
    $gitignoreContent | Out-File -FilePath $gitignorePath -Encoding utf8
    Write-Host "Created new .gitignore" -ForegroundColor Green
} else {
    $current = Get-Content $gitignorePath
    if ($current -notcontains "bin/" -or $current -notcontains "obj/" -or $current -notcontains ".vs/") {
        Add-Content $gitignorePath "`r`nbin/`r`nobj/`r`n.vs/"
        Write-Host "Updated .gitignore with bin/, obj/, .vs/" -ForegroundColor Green
    }
}
 
git rm -r --cached bin obj .vs 2>$null
Write-Host "Removed bin/, obj/, .vs/ from Git index" -ForegroundColor Yellow
 
git commit -m "Remove build artifacts from repo and update .gitignore" 2>$null
git push
Write-Host "Pushed cleanup commit to Azure DevOps" -ForegroundColor Yellow
 
Write-Host "Deleting local bin/, obj/, .vs/ ..." -ForegroundColor Cyan
if (Test-Path bin) { Remove-Item -Recurse -Force bin }
if (Test-Path obj) { Remove-Item -Recurse -Force obj }
if (Test-Path .vs) { Remove-Item -Recurse -Force .vs }
 
attrib -R *.* /S
 
Write-Host "=== Cleanup complete! Open Visual Studio and Rebuild Solution. ===" -ForegroundColor Green