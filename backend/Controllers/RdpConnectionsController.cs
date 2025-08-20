using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RdpManagerAPI.Data;
using RdpManagerAPI.Models;
using RdpManagerAPI.Services;

namespace RdpManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RdpConnectionsController : ControllerBase
    {
        private readonly RdpManagerDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IRdpConnectionService _rdpConnectionService;

        public RdpConnectionsController(
            RdpManagerDbContext context, 
            IPasswordService passwordService,
            IRdpConnectionService rdpConnectionService)
        {
            _context = context;
            _passwordService = passwordService;
            _rdpConnectionService = rdpConnectionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RdpConnectionResponseDto>>> GetConnections()
        {
            var connections = await _context.RdpConnections
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            var response = connections.Select(c => new RdpConnectionResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                ServerAddress = c.ServerAddress,
                Port = c.Port,
                Username = c.Username,
                HasPassword = !string.IsNullOrEmpty(c.EncryptedPassword),
                Description = c.Description,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                IsActive = c.IsActive
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RdpConnectionResponseDto>> GetConnection(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            var response = new RdpConnectionResponseDto
            {
                Id = connection.Id,
                Name = connection.Name,
                ServerAddress = connection.ServerAddress,
                Port = connection.Port,
                Username = connection.Username,
                HasPassword = !string.IsNullOrEmpty(connection.EncryptedPassword),
                Description = connection.Description,
                CreatedAt = connection.CreatedAt,
                UpdatedAt = connection.UpdatedAt,
                IsActive = connection.IsActive
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<RdpConnectionResponseDto>> CreateConnection(CreateRdpConnectionDto dto)
        {
            var connection = new RdpConnection
            {
                Name = dto.Name,
                ServerAddress = dto.ServerAddress,
                Port = dto.Port,
                Username = dto.Username,
                EncryptedPassword = !string.IsNullOrEmpty(dto.Password) 
                    ? _passwordService.EncryptPassword(dto.Password) 
                    : null,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.RdpConnections.Add(connection);
            await _context.SaveChangesAsync();

            var response = new RdpConnectionResponseDto
            {
                Id = connection.Id,
                Name = connection.Name,
                ServerAddress = connection.ServerAddress,
                Port = connection.Port,
                Username = connection.Username,
                HasPassword = !string.IsNullOrEmpty(connection.EncryptedPassword),
                Description = connection.Description,
                CreatedAt = connection.CreatedAt,
                UpdatedAt = connection.UpdatedAt,
                IsActive = connection.IsActive
            };

            return CreatedAtAction(nameof(GetConnection), new { id = connection.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateConnection(int id, UpdateRdpConnectionDto dto)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            connection.Name = dto.Name;
            connection.ServerAddress = dto.ServerAddress;
            connection.Port = dto.Port;
            connection.Username = dto.Username;
            
            // Atualizar senha apenas se fornecida
            if (!string.IsNullOrEmpty(dto.Password))
            {
                connection.EncryptedPassword = _passwordService.EncryptPassword(dto.Password);
            }
            
            connection.Description = dto.Description;
            connection.IsActive = dto.IsActive;
            connection.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConnection(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            connection.IsActive = false;
            connection.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id}/connect")]
        public async Task<ActionResult<object>> ConnectToRdp(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            try
            {
                // Testar conectividade primeiro
                var isReachable = await _rdpConnectionService.IsServerReachable(
                    connection.ServerAddress, connection.Port);

                if (!isReachable)
                {
                    return BadRequest(new 
                    { 
                        error = "Servidor não acessível", 
                        message = $"Não foi possível conectar ao servidor {connection.ServerAddress}:{connection.Port}",
                        serverAddress = connection.ServerAddress,
                        port = connection.Port
                    });
                }

                // Descriptografar senha se existir
                string? password = null;
                if (!string.IsNullOrEmpty(connection.EncryptedPassword))
                {
                    password = _passwordService.DecryptPassword(connection.EncryptedPassword);
                }

                // Gerar URL do protocol handler
                var rdpUrl = GenerateRdpUrl(connection, password);

                // Iniciar conexão RDP (como fallback)
                var process = await _rdpConnectionService.StartRdpConnection(connection, password);

                return Ok(new
                {
                    message = "Conexão RDP iniciada com sucesso!",
                    connection = new
                    {
                        connection.Name,
                        connection.ServerAddress,
                        connection.Port,
                        connection.Username,
                        HasPassword = !string.IsNullOrEmpty(connection.EncryptedPassword)
                    },
                    rdpUrl = rdpUrl, // URL para abrir direto do navegador
                    processId = process.Id,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new 
                { 
                    error = "Erro ao conectar", 
                    message = ex.Message,
                    details = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("{id}/rdp-url")]
        public async Task<ActionResult<object>> GetRdpUrl(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            try
            {
                // Descriptografar senha se existir
                string? password = null;
                if (!string.IsNullOrEmpty(connection.EncryptedPassword))
                {
                    password = _passwordService.DecryptPassword(connection.EncryptedPassword);
                }

                var rdpUrl = GenerateRdpUrl(connection, password);

                return Ok(new
                {
                    rdpUrl = rdpUrl,
                    serverAddress = connection.ServerAddress,
                    port = connection.Port,
                    username = connection.Username,
                    name = connection.Name
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new 
                { 
                    error = "Erro ao gerar URL RDP", 
                    message = ex.Message 
                });
            }
        }

        private string GenerateRdpUrl(RdpConnection connection, string? password = null)
        {
            // Usar formato mais simples que é melhor suportado pelos navegadores
            // Formato básico: rdp://servidor:porta ou ms-rd://servidor:porta
            
            // Tentar primeiro o protocol handler ms-rd que é mais específico do Windows
            var serverWithPort = $"{connection.ServerAddress}:{connection.Port}";
            
            // Se tiver username, incluir na URL
            if (!string.IsNullOrEmpty(connection.Username))
            {
                var encodedUsername = Uri.EscapeDataString(connection.Username);
                return $"ms-rd://{encodedUsername}@{serverWithPort}";
            }
            
            return $"ms-rd://{serverWithPort}";
        }

        [HttpPost("{id}/test")]
        public async Task<ActionResult<object>> TestConnection(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            try
            {
                var isReachable = await _rdpConnectionService.IsServerReachable(
                    connection.ServerAddress, connection.Port);

                return Ok(new
                {
                    isReachable,
                    serverAddress = connection.ServerAddress,
                    port = connection.Port,
                    message = isReachable 
                        ? "Servidor acessível" 
                        : "Servidor não acessível ou timeout",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new 
                { 
                    error = "Erro ao testar conexão", 
                    message = ex.Message 
                });
            }
        }

        [HttpGet("{id}/rdp-file")]
        public async Task<ActionResult> DownloadRdpFile(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            try
            {
                var rdpContent = await _rdpConnectionService.GenerateRdpFile(connection);
                var fileName = $"{connection.Name.Replace(" ", "_")}.rdp";
                
                return File(
                    System.Text.Encoding.UTF8.GetBytes(rdpContent),
                    "application/rdp",
                    fileName
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new 
                { 
                    error = "Erro ao gerar arquivo RDP", 
                    message = ex.Message 
                });
            }
        }

        [HttpGet("{id}/password")]
        public async Task<ActionResult<object>> GetPassword(int id)
        {
            var connection = await _context.RdpConnections
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (connection == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(connection.EncryptedPassword))
            {
                return Ok(new { password = "" });
            }

            try
            {
                var decryptedPassword = _passwordService.DecryptPassword(connection.EncryptedPassword);
                return Ok(new { password = decryptedPassword });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Erro ao descriptografar senha", details = ex.Message });
            }
        }
    }
}
