@echo off
echo Starting API Server in a new window...
start "HMAC API Server" cmd /k "cd HMACDemo && dotnet run"

echo Waiting for server to start...
timeout /t 5 /nobreak >nul

echo.
echo Starting Client...
echo.
cd HMACDemo.Client
dotnet run

pause
