@echo off
setlocal
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%fx%\csc.exe" set "fx=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
"%fx%\csc.exe" /nologo /target:winexe /optimize+ /lib:"%fx%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /out:MerryChristmas.exe Merry.cs
exit /b %errorlevel%
