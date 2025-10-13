@echo off
chcp 936 > nul

echo 开始导出

:: 切换到脚本所在目录
pushd "%~dp0"

:: 检查是否存在.proto文件
dir /b *.proto >nul 2>&1 || (
    echo 错误：当前目录下未找到.proto文件
    pause
    exit /b 1
)

:: 检查protoc是否存在
if not exist "bin\protoc.exe" (
    echo 错误：未找到bin\protoc.exe
    pause
    exit /b 1
)

for %%f in (*.proto) do (
    echo 正在处理: %%f
    bin\protoc.exe --proto_path=include --csharp_out=CSharp "%%f"
    if errorlevel 1 (
        echo 错误：处理 %%f 失败
        pause
        exit /b 1
    )
)

echo 脚本执行完成，按任意键退出...
pause