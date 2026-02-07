@echo off
cd /d "%~dp0"
"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" IOT.csproj -p:Configuration=Debug -p:Platform=x64
if %ERRORLEVEL% equ 0 (
    start "" "bin\x64\Debug\IOT.exe"
) else (
    pause
)