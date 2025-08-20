# Script principal para iniciar toda a aplicação RDP Manager
Write-Host "🎯 RDP Manager - Iniciando Aplicação Completa" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan

# Verificar se está no diretório correto
$projectPath = "b:\higor\Projetos\rdpmanager-v2"
if (!(Test-Path $projectPath)) {
    Write-Host "❌ Diretório do projeto não encontrado: $projectPath" -ForegroundColor Red
    exit 1
}

Set-Location $projectPath

# Finalizar processos existentes
Write-Host "🧹 Limpando processos existentes..." -ForegroundColor Yellow
Get-Process | Where-Object {$_.ProcessName -eq "RdpManagerAPI"} | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process | Where-Object {$_.ProcessName -eq "node"} | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 3

Write-Host "✅ Limpeza concluída!" -ForegroundColor Green

# Iniciar Backend em nova janela
Write-Host "🚀 Iniciando Backend..." -ForegroundColor Green
Start-Process PowerShell -ArgumentList "-NoExit", "-File", "$projectPath\start-backend.ps1"
Start-Sleep -Seconds 5

# Iniciar Frontend em nova janela
Write-Host "🚀 Iniciando Frontend..." -ForegroundColor Green
Start-Process PowerShell -ArgumentList "-NoExit", "-File", "$projectPath\start-frontend.ps1"
Start-Sleep -Seconds 3

# Aguardar um pouco e abrir navegador
Write-Host "🌐 Aguardando serviços iniciarem..." -ForegroundColor Yellow
Start-Sleep -Seconds 8

Write-Host "🎉 Aplicação iniciada com sucesso!" -ForegroundColor Green
Write-Host "📍 Backend: http://localhost:5204" -ForegroundColor White
Write-Host "📍 Frontend: http://localhost:3000" -ForegroundColor White
Write-Host "" -ForegroundColor White
Write-Host "💡 Abrindo navegador..." -ForegroundColor Yellow

# Abrir navegador
Start-Process "http://localhost:3000"

Write-Host "✅ Processo de inicialização concluído!" -ForegroundColor Green
Write-Host "⏹️ Pressione qualquer tecla para fechar este terminal..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
