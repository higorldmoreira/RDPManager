namespace RdpManagerAPI.Models
{
    public class CreateRdpConnectionDto
    {
        public string Name { get; set; } = string.Empty;
        public string ServerAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 3389;
        public string Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Description { get; set; }
    }
    
    public class UpdateRdpConnectionDto
    {
        public string Name { get; set; } = string.Empty;
        public string ServerAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 3389;
        public string Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
    
    public class RdpConnectionResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ServerAddress { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Username { get; set; } = string.Empty;
        public bool HasPassword { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
