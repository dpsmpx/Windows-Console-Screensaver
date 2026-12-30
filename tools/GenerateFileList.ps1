# GenerateFileList.ps1
$projectPath = Get-Location
$outputFile = "$projectPath\proj_files.txt"

# Получаем список всех файлов в папке проекта (включая подпапки)
Get-ChildItem -Path $projectPath -Recurse -File |
    Select-Object -ExpandProperty Name |
    Out-File -FilePath $outputFile -Encoding UTF8

Write-Host "Список файлов сохранён в $outputFile"
