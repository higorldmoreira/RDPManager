using Microsoft.EntityFrameworkCore;
using RdpManagerAPI.Models;

namespace RdpManagerAPI.Data
{
    public class RdpManagerDbContext : DbContext
    {
        public RdpManagerDbContext(DbContextOptions<RdpManagerDbContext> options) : base(options)
        {
        }

        public DbSet<RdpConnection> RdpConnections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações do modelo
            modelBuilder.Entity<RdpConnection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ServerAddress).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Username).HasMaxLength(100);
                entity.Property(e => e.EncryptedPassword).HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);

                // Índices
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ServerAddress);
                entity.HasIndex(e => e.IsActive);
            });

            // Dados iniciais
            modelBuilder.Entity<RdpConnection>().HasData(
                new RdpConnection
                {
                    Id = 1,
                    Name = "Servidor de Desenvolvimento",
                    ServerAddress = "192.168.1.100",
                    Port = 3389,
                    Username = "admin",
                    Description = "Servidor principal de desenvolvimento",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new RdpConnection
                {
                    Id = 2,
                    Name = "Servidor de Produção",
                    ServerAddress = "192.168.1.200",
                    Port = 3389,
                    Username = "prod_user",
                    Description = "Servidor de produção - usar com cuidado",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}
