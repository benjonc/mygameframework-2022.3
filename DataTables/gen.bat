set WORKSPACE=../

set LUBAN_DLL=%WORKSPACE%/Tools/ExcelToolNew/Luban/Luban.dll
set CONF_ROOT=%WORKSPACE%/DataTables

dotnet %LUBAN_DLL% ^
    -t client ^
    -c cs-bin ^
    -d bin  ^
    --conf %CONF_ROOT%/luban.conf ^
    -x outputCodeDir=%WORKSPACE%/Client/Assets/Scripts/4_Config/Tables ^
    -x outputDataDir=%WORKSPACE%/Client/Assets/GameRes/Tables ^
    -x pathValidator.rootDir=%WORKSPACE%
 
pause