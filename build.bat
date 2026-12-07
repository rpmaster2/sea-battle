@echo off
setlocal
cd /d "%~dp0"

set CSC=%WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v2.0.50727\csc.exe
if not exist "%CSC%" goto nocsc

set ICON=
if exist app.ico set ICON=/win32icon:app.ico

echo Compiling with "%CSC%"
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 %ICON% /out:SeaBattle.exe /resource:sounds\hit.wav,SeaBattle.Sounds.hit.wav /resource:sounds\miss.wav,SeaBattle.Sounds.miss.wav /resource:sounds\click.wav,SeaBattle.Sounds.click.wav Program.cs AppSettings.cs Loc.cs Game.cs Ux.cs Controls.cs Screens.cs MainForm.cs ShipArt.cs SoundFx.cs /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll
if errorlevel 1 goto failed

echo.
echo Build complete: SeaBattle.exe
exit /b 0

:nocsc
echo.
echo Could not find the .NET Framework 2.0 / 3.5 C# compiler.
echo Install .NET Framework 3.5, or run this script from a Visual Studio 2005/2008 command prompt.
exit /b 1

:failed
echo.
echo Build failed.
exit /b 1

