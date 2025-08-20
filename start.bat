@echo off
echo Iniciando RDP Manager v2...
echo.

echo Iniciando Backend (API C#)...
start "RDP Manager API" cmd /k "cd /d backend && dotnet run"

echo Aguardando API inicializar...
timeout /t 5 /nobreak >nul

echo Iniciando Frontend (React)...
start "RDP Manager Frontend" cmd /k "cd /d frontend && npm start"

echo.
echo RDP Manager v2 iniciado!
echo API: http://localhost:5204
echo Frontend: http://localhost:3000
echo.
echo Pressione qualquer tecla para sair...
pause >nul
