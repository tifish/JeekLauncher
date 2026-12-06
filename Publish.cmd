@echo off
rem Publishes a Native AOT Release build to .\publish.
rem Usage: Publish.cmd [runtime]
rem   runtime : RID, default win-x64
setlocal
set "RID=%~1"
if "%RID%"=="" set "RID=win-x64"

set "OUT=%~dp0publish"

echo Publishing Release for %RID% (Native AOT) -^> "%OUT%"
if exist "%OUT%" rmdir /s /q "%OUT%"

dotnet publish "%~dp0JeekLauncher\JeekLauncher.csproj" -c Release -r %RID% -p:PublishAot=true -o "%OUT%"
if errorlevel 1 (
    echo.
    echo Publish FAILED. If a file is locked, close the published app and retry.
    pause
    exit /b 1
)

rem Include version-controlled runtime files from bin\ (not copied by csproj) and strip symbols.
xcopy /E /I /Y "%~dp0bin\Data" "%OUT%\Data" >nul
xcopy /E /I /Y "%~dp0bin\Scripts" "%OUT%\Scripts" >nul
del /S /Q "%OUT%\*.pdb" "%OUT%\*.lib" >nul 2>&1

echo.
echo Published -^> "%OUT%"
echo   Executable : %OUT%\JeekLauncher.exe
pause
