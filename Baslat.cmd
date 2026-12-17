@echo off
setlocal
cd /d "%~dp0"
set "ASPNETCORE_ENVIRONMENT=Development"
set "ASPNETCORE_URLS=http://localhost:5091"
set "DOTNET_ROLL_FORWARD=Major"
if not exist "dist\chat-bot-ui\browser\index.csr.html" (
  if not exist "node_modules\@angular\cli\bin\ng.js" (
    call npm ci
    if errorlevel 1 goto fail
  )
  node node_modules\@angular\cli\bin\ng.js build
  if errorlevel 1 goto fail
)
dotnet build ChatBotApi.csproj -c Release
if errorlevel 1 goto fail
echo http://localhost:5091
dotnet bin\Release\net9.0\ChatBotApi.dll
if errorlevel 1 goto fail
exit /b 0
:fail
pause
exit /b 1
