using System.ComponentModel.DataAnnotations;

namespace RdpManagerAPI.Models
{
    public class RdpConnection
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string ServerAddress { get; set; } = string.Empty;
        
        public int Port { get; set; } = 3389;
        
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? EncryptedPassword { get; set; }
        
        [StringLength(255)]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
    }
}
