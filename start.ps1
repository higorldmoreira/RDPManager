# Script para iniciar o RDP Manager v2 no PowerShell

Write-Host "Iniciando RDP Manager v2..." -ForegroundColor Green
Write-Host ""

# Função para verificar se um comando existe
function Test-Command($command) {
    try {
        Get-Command $command -ErrorAction Stop
        return $true
    } catch {
        return $false
    }
}

# Verificar pré-requisitos
Write-Host "Verificando pré-requisitos..." -ForegroundColor Yellow

if (-not (Test-Command "dotnet")) {
    Write-Host "ERRO: .NET SDK não encontrado. Instale o .NET 8 SDK." -ForegroundColor Red
    exit 1
}

if (-not (Test-Command "npm")) {
    Write-Host "ERRO: Node.js/npm não encontrado. Instale o Node.js." -ForegroundColor Red
    exit 1
}

Write-Host "✓ Pré-requisitos OK" -ForegroundColor Green
Write-Host ""

# Iniciar Backend
Write-Host "Iniciando Backend (API C#)..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\backend'; dotnet run"

# Aguardar um pouco para a API inicializar
Write-Host "Aguardando API inicializar..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Iniciar Frontend
Write-Host "Iniciando Frontend (React)..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\frontend'; npm start"

Write-Host ""
Write-Host "RDP Manager v2 iniciado!" -ForegroundColor Green
Write-Host "API: http://localhost:5204" -ForegroundColor Cyan
Write-Host "Frontend: http://localhost:3000" -ForegroundColor Cyan
Write-Host ""
Write-Host "Pressione qualquer tecla para sair..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
