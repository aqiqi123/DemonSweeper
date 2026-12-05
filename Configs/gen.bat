set WORKSPACE=..
set LUBAN_DLL=%WORKSPACE%\Configs\Tools\Luban\Luban.dll
set CONF_ROOT=%WORKSPACE%\Configs

dotnet %LUBAN_DLL% ^
    -t all ^
    -c cs-bin ^
    -d bin ^
    --conf %CONF_ROOT%\luban.conf ^
    -x outputCodeDir=%WORKSPACE%\Assets\Scripts\Generated ^
    -x outputDataDir=%WORKSPACE%\Assets\GameRes\Configs

pause