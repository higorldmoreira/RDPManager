@echo off
:: RDP Manager - Inicializador Direto
echo Iniciando RDP Manager...

:: Matar processos antigos
taskkill /F /IM "RdpManagerAPI.exe" >nul 2>&1
taskkill /F /IM "node.exe" >nul 2>&1

:: Esperar
ping localhost -n 4 >nul

:: Iniciar Backend
echo Iniciando Backend...
start cmd /k "cd /d b:\higor\Projetos\rdpmanager-v2\backend && dotnet run"

:: Esperar Backend carregar
ping localhost -n 10 >nul

:: Iniciar Frontend  
echo Iniciando Frontend...
start cmd /k "cd /d b:\higor\Projetos\rdpmanager-v2\frontend && npm start"

:: Esperar Frontend carregar e abrir navegador
ping localhost -n 15 >nul
start http://localhost:3000

echo.
echo Aplicacao iniciada!
echo Frontend: http://localhost:3000
echo Backend: http://localhost:5204
echo.
echo Feche esta janela quando terminar de usar a aplicacao.
pause
