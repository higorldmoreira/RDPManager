# Script para iniciar o Backend da aplicação RDP Manager
Write-Host "🚀 Iniciando Backend RDP Manager..." -ForegroundColor Green

# Navegar para o diretório do backend
Set-Location "b:\higor\Projetos\rdpmanager-v2\backend"

# Verificar se há processos antigos e finalizar
Write-Host "🔄 Verificando processos existentes..." -ForegroundColor Yellow
try {
    Get-Process -Name "RdpManagerAPI" -ErrorAction SilentlyContinue | Stop-Process -Force
} catch {
    # Processo não encontrado, continuar
}
Start-Sleep -Seconds 2

# Compilar a aplicação
Write-Host "🔨 Compilando aplicação..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Erro na compilação!" -ForegroundColor Red
    Read-Host "Pressione Enter para sair"
    exit 1
}

# Iniciar aplicação
Write-Host "▶️ Iniciando servidor na porta 5204..." -ForegroundColor Green
dotnet run --urls "http://localhost:5204"

Write-Host "✅ Backend finalizado!" -ForegroundColor Green
