using System.Diagnostics;
using System.Text;
using RdpManagerAPI.Models;

namespace RdpManagerAPI.Services
{
    public interface IRdpConnectionService
    {
        Task<string> GenerateRdpFile(RdpConnection connection, string? password = null);
        Task<bool> TestConnection(RdpConnection connection);
        Task<Process> StartRdpConnection(RdpConnection connection, string? password = null);
        Task<bool> IsServerReachable(string serverAddress, int port);
    }

    public class RdpConnectionService : IRdpConnectionService
    {
        private readonly IPasswordService _passwordService;
        private readonly ILogger<RdpConnectionService> _logger;

        public RdpConnectionService(IPasswordService passwordService, ILogger<RdpConnectionService> logger)
        {
            _passwordService = passwordService;
            _logger = logger;
        }

        public async Task<string> GenerateRdpFile(RdpConnection connection, string? password = null)
        {
            try
            {
                // Descriptografar senha se não fornecida
                if (password == null && !string.IsNullOrEmpty(connection.EncryptedPassword))
                {
                    password = _passwordService.DecryptPassword(connection.EncryptedPassword);
                }

                var rdpContent = new StringBuilder();
                
                // Configurações básicas do RDP
                rdpContent.AppendLine("screen mode id:i:2"); // Tela cheia
                rdpContent.AppendLine("use multimon:i:0");
                rdpContent.AppendLine("desktopwidth:i:1920");
                rdpContent.AppendLine("desktopheight:i:1080");
                rdpContent.AppendLine("session bpp:i:32"); // 32-bit color
                rdpContent.AppendLine("winposstr:s:0,3,0,0,800,600");
                rdpContent.AppendLine("compression:i:1");
                rdpContent.AppendLine("keyboardhook:i:2");
                rdpContent.AppendLine("audiocapturemode:i:0");
                rdpContent.AppendLine("videoplaybackmode:i:1");
                rdpContent.AppendLine("connection type:i:7");
                rdpContent.AppendLine("networkautodetect:i:1");
                rdpContent.AppendLine("bandwidthautodetect:i:1");
                rdpContent.AppendLine("displayconnectionbar:i:1");
                rdpContent.AppendLine("enableworkspacereconnect:i:0");
                rdpContent.AppendLine("disable wallpaper:i:0");
                rdpContent.AppendLine("allow font smoothing:i:0");
                rdpContent.AppendLine("allow desktop composition:i:0");
                rdpContent.AppendLine("disable full window drag:i:1");
                rdpContent.AppendLine("disable menu anims:i:1");
                rdpContent.AppendLine("disable themes:i:0");
                rdpContent.AppendLine("disable cursor setting:i:0");
                rdpContent.AppendLine("bitmapcachepersistenable:i:1");
                
                // Conexão
                rdpContent.AppendLine($"full address:s:{connection.ServerAddress}:{connection.Port}");
                
                // Autenticação
                if (!string.IsNullOrEmpty(connection.Username))
                {
                    rdpContent.AppendLine($"username:s:{connection.Username}");
                }
                
                // Configurações de segurança
                rdpContent.AppendLine("authentication level:i:2");
                rdpContent.AppendLine("prompt for credentials:i:0");
                rdpContent.AppendLine("negotiate security layer:i:1");
                
                // Gateway (se necessário)
                rdpContent.AppendLine("gatewayhostname:s:");
                rdpContent.AppendLine("gatewayusagemethod:i:4");
                rdpContent.AppendLine("gatewaycredentialssource:i:4");
                
                // Redirecionamentos
                rdpContent.AppendLine("redirectclipboard:i:1");
                rdpContent.AppendLine("redirectprinters:i:1");
                rdpContent.AppendLine("redirectcomports:i:0");
                rdpContent.AppendLine("redirectsmartcards:i:1");
                rdpContent.AppendLine("redirectdrives:i:0");

                return rdpContent.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar arquivo RDP para conexão {ConnectionId}", connection.Id);
                throw new InvalidOperationException("Erro ao gerar configuração RDP", ex);
            }
        }

        public async Task<Process> StartRdpConnection(RdpConnection connection, string? password = null)
        {
            try
            {
                // Gerar arquivo RDP temporário
                var rdpContent = await GenerateRdpFile(connection, password);
                var tempPath = Path.GetTempPath();
                var rdpFileName = $"rdp_connection_{connection.Id}_{DateTime.Now:yyyyMMddHHmmss}.rdp";
                var rdpFilePath = Path.Combine(tempPath, rdpFileName);

                // Escrever arquivo RDP
                await File.WriteAllTextAsync(rdpFilePath, rdpContent, Encoding.UTF8);

                _logger.LogInformation("Arquivo RDP criado: {FilePath}", rdpFilePath);

                // Configurar processo para abrir RDP
                var processInfo = new ProcessStartInfo
                {
                    FileName = "mstsc.exe",
                    Arguments = $"\"{rdpFilePath}\"",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };

                // Se tiver senha, passar como argumento
                if (!string.IsNullOrEmpty(password))
                {
                    // Criar arquivo de credenciais temporário (mais seguro)
                    var credPath = await CreateCredentialFile(connection.Username, password);
                    processInfo.Arguments += $" /v:{connection.ServerAddress}:{connection.Port}";
                }

                var process = Process.Start(processInfo);
                
                if (process != null)
                {
                    _logger.LogInformation("Conexão RDP iniciada para {ServerAddress}:{Port}", 
                        connection.ServerAddress, connection.Port);
                    
                    // Agendar limpeza do arquivo temporário
                    _ = Task.Delay(TimeSpan.FromMinutes(5)).ContinueWith(_ =>
                    {
                        try
                        {
                            if (File.Exists(rdpFilePath))
                                File.Delete(rdpFilePath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Não foi possível excluir arquivo RDP temporário: {FilePath}", rdpFilePath);
                        }
                    });
                }

                return process ?? throw new InvalidOperationException("Não foi possível iniciar o processo RDP");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao iniciar conexão RDP para {ServerAddress}:{Port}", 
                    connection.ServerAddress, connection.Port);
                throw;
            }
        }

        public async Task<bool> TestConnection(RdpConnection connection)
        {
            try
            {
                return await IsServerReachable(connection.ServerAddress, connection.Port);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Erro ao testar conexão com {ServerAddress}:{Port}", 
                    connection.ServerAddress, connection.Port);
                return false;
            }
        }

        public async Task<bool> IsServerReachable(string serverAddress, int port)
        {
            try
            {
                using var client = new System.Net.Sockets.TcpClient();
                var connectTask = client.ConnectAsync(serverAddress, port);
                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
                
                var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                
                if (completedTask == connectTask && client.Connected)
                {
                    _logger.LogInformation("Servidor {ServerAddress}:{Port} está acessível", serverAddress, port);
                    return true;
                }
                
                _logger.LogWarning("Servidor {ServerAddress}:{Port} não está acessível ou timeout", serverAddress, port);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Erro ao verificar conectividade com {ServerAddress}:{Port}", serverAddress, port);
                return false;
            }
        }

        private async Task<string> CreateCredentialFile(string username, string password)
        {
            // Por segurança, não vamos criar arquivo de credenciais em disco
            // Em vez disso, vamos usar o Windows Credential Manager ou variáveis de ambiente
            // Por enquanto, retornamos string vazia
            return string.Empty;
        }
    }
}
