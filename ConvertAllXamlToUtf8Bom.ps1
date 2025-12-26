# ConvertAllXamlToUtf8Bom.ps1
# すべてのXAMLファイルをUTF-8 BOM付きに変換

$projectPath = "Net10.Maui.Grpc.IssueBoard"
$utf8BOM = New-Object System.Text.UTF8Encoding $true

Get-ChildItem -Path $projectPath -Filter "*.xaml" -Recurse -File | ForEach-Object {
    try {
        $content = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
        [System.IO.File]::WriteAllText($_.FullName, $content, $utf8BOM)
        Write-Host "? Converted: $($_.Name)" -ForegroundColor Green
    }
    catch {
        Write-Host "? Failed: $($_.Name) - $_" -ForegroundColor Red
    }
}

Write-Host "`n完了: すべてのXAMLファイルをUTF-8 BOM付きに変換しました" -ForegroundColor Cyan
