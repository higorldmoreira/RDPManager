# Script para iniciar o Frontend da aplicação RDP Manager
Write-Host "🚀 Iniciando Frontend RDP Manager..." -ForegroundColor Green

# Navegar para o diretório do frontend
Set-Location "b:\higor\Projetos\rdpmanager-v2\frontend"

# Verificar se há processos Node.js antigos
Write-Host "🔄 Verificando processos Node.js existentes..." -ForegroundColor Yellow
try {
    Get-Process -Name "node" -ErrorAction SilentlyContinue | Where-Object {$_.CommandLine -like "*react-scripts*"} | Stop-Process -Force
} catch {
    # Processo não encontrado, continuar
}
Start-Sleep -Seconds 2

# Verificar se node_modules existe, se não, instalar dependências
if (-not (Test-Path "node_modules")) {
    Write-Host "📦 Instalando dependências..." -ForegroundColor Yellow
    npm install
}

# Iniciar aplicação React
Write-Host "▶️ Iniciando servidor de desenvolvimento na porta 3000..." -ForegroundColor Green
npm start

Write-Host "✅ Frontend finalizado!" -ForegroundColor Green
