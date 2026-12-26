@echo off
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
%CSC% /nologo /target:winexe /optimize+ /platform:anycpu ^
  /out:"%~dp0WinterSnowOverlay.exe" ^
  /reference:System.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Windows.Forms.dll ^
  "%~dp0SnowOverlay.cs"
if %ERRORLEVEL% NEQ 0 (
  echo Build failed!
  exit /b 1
)
echo Built WinterSnowOverlay.exe successfully!
