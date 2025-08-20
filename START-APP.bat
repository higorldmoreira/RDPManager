@echo off
title RDP Manager - Startup
color 0A

echo.
echo ========================================
echo   RDP Manager - Iniciando Aplicacao
echo ========================================
echo.

cd /d "b:\higor\Projetos\rdpmanager-v2"

:: Parar processos existentes
echo [1/4] Finalizando processos antigos...
taskkill /F /IM "RdpManagerAPI.exe" 2>nul
taskkill /F /IM "node.exe" 2>nul
timeout /t 2 /nobreak >nul

:: Iniciar Backend em nova janela
echo [2/4] Iniciando Backend...
start "RDP Manager - Backend" cmd /k "cd /d b:\higor\Projetos\rdpmanager-v2\backend && dotnet build && dotnet run --urls http://localhost:5204"

:: Aguardar backend inicializar
echo [3/4] Aguardando Backend inicializar...
timeout /t 10 /nobreak >nul

:: Iniciar Frontend em nova janela
echo [4/4] Iniciando Frontend...
start "RDP Manager - Frontend" cmd /k "cd /d b:\higor\Projetos\rdpmanager-v2\frontend && npm start"

:: Aguardar e abrir navegador
echo.
echo Aguardando aplicacao carregar...
timeout /t 15 /nobreak >nul

echo Abrindo aplicacao no navegador...
start http://localhost:3000

echo.
echo ========================================
echo   Aplicacao iniciada com sucesso!
echo   Backend:  http://localhost:5204
echo   Frontend: http://localhost:3000
echo ========================================
echo.
echo Pressione qualquer tecla para sair...
pause >nul
echo.
echo ► Backend: http://localhost:5204
echo ► Frontend: http://localhost:3000
echo.
echo Abrindo navegador...
start http://localhost:3000

echo.
echo Pressione qualquer tecla para fechar...
pause >nul
