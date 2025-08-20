@echo off
title RDP Manager
echo Iniciando RDP Manager...

:: Finalizar processos antigos
taskkill /F /IM "RdpManagerAPI.exe" 2>nul
taskkill /F /IM "node.exe" 2>nul

:: Aguardar
timeout /t 3 /nobreak >nul

:: Iniciar Backend
echo Iniciando Backend...
start "Backend" cmd /k "cd b:\higor\Projetos\rdpmanager-v2\backend && dotnet run"

:: Aguardar backend
timeout /t 8 /nobreak >nul

:: Iniciar Frontend
echo Iniciando Frontend...
start "Frontend" cmd /k "cd b:\higor\Projetos\rdpmanager-v2\frontend && npm start"

:: Aguardar e abrir navegador
timeout /t 12 /nobreak >nul
start http://localhost:3000

echo.
echo Aplicacao iniciada!
echo Backend: http://localhost:5204
echo Frontend: http://localhost:3000
echo.
pause
