Write-Host "Start exporting..."

# 切换到脚本所在目录
Set-Location -Path $PSScriptRoot

# 递归检查include目录及其子目录中的.proto文件
$protoFiles = Get-ChildItem -Path "include" -Filter "*.proto" -Recurse
if ($protoFiles.Count -eq 0) {
    Write-Host "Error: No .proto files found in include directory or its subdirectories"
    Write-Host "Current directory: $(Get-Location)"
    if (Test-Path "include") {
        Write-Host "Directory structure:"
        Get-ChildItem "include" -Recurse | ForEach-Object {
            if ($_.PSIsContainer) {
                Write-Host "  [DIR] $($_.FullName.Replace($PWD.Path + '\', ''))"
            } else {
                Write-Host "  [FILE] $($_.FullName.Replace($PWD.Path + '\', ''))"
            }
        }
    } else {
        Write-Host "include directory does not exist"
    }
    Read-Host "Press any key to exit..."
    exit 1
}

Write-Host "Found $($protoFiles.Count) .proto files:"
foreach ($file in $protoFiles) {
    Write-Host "  - $($file.FullName.Replace($PWD.Path + '\', ''))"
}

# 检查protoc是否存在
if (-not (Test-Path "bin\protoc.exe")) {
    Write-Host "Error: bin\protoc.exe not found"
    Read-Host "Press any key to exit..."
    exit 1
}

# 创建CSharp输出目录（如果不存在）
$csharpOutDir = "CSharp"
if (-not (Test-Path $csharpOutDir)) {
    New-Item -ItemType Directory -Path $csharpOutDir -Force | Out-Null
    Write-Host "Created output directory: $csharpOutDir"
}

# 处理每个.proto文件
$successCount = 0
$failCount = 0

foreach ($file in $protoFiles) {
    $relativePath = $file.FullName.Replace($PWD.Path + '\', '')
    Write-Host "Processing: $relativePath"
    
    # 获取文件相对于include目录的路径
    $relativeToInclude = $file.FullName.Replace((Join-Path $PWD.Path "include") + '\', '')
    
    # 使用当前目录作为proto_path，并指定文件的相对路径
    & "bin\protoc.exe" --proto_path=. --csharp_out=$csharpOutDir "include\$relativeToInclude"
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ✓ Success: $($file.Name)" -ForegroundColor Green
        $successCount++
    } else {
        Write-Host "  ✗ Failed: $($file.Name)" -ForegroundColor Red
        $failCount++
        
        # 显示详细错误信息
        Write-Host "  Error details: LASTEXITCODE = $LASTEXITCODE" -ForegroundColor Yellow
    }
}

Write-Host "`nProcessing completed:"
Write-Host "  Success: $successCount" -ForegroundColor Green
Write-Host "  Failed: $failCount" -ForegroundColor Red

if ($failCount -eq 0) {
    Write-Host "All files processed successfully!" -ForegroundColor Green
} else {
    Write-Host "Some files failed to process." -ForegroundColor Yellow
}

Write-Host "Press any key to exit..."
Read-Host