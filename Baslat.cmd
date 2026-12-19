@echo off
setlocal
cd /d "%~dp0"
set "ASPNETCORE_ENVIRONMENT=Development"
set "ASPNETCORE_URLS=http://localhost:5091"
set "DOTNET_ROLL_FORWARD=Major"
if /i "%~1"=="admin" (
  set "LocalDemo=true"
  set "AdminDemo=true"
  set "DemoTests=false"
  set "OpenDemoBrowser=true"
  set "ASPNETCORE_URLS=http://localhost:5092"
)
if not exist "node_modules\@angular\cli\bin\ng.js" (
  call npm ci
  if errorlevel 1 goto fail
)
node node_modules\@angular\cli\bin\ng.js build
if errorlevel 1 goto fail
dotnet build ChatBotApi.csproj -c Release
if errorlevel 1 goto fail
echo %ASPNETCORE_URLS%
dotnet bin\Release\net9.0\ChatBotApi.dll
if errorlevel 1 goto fail
exit /b 0
:fail
pause
exit /b 1
