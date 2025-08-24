using LegalAI.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LegalAI.Api.Data
{
    public class LegalAIDbContext : DbContext
    {
        public LegalAIDbContext(DbContextOptions<LegalAIDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<UsuarioRol> UsuarioRoles { get; set; }
        public DbSet<Contrato> Contratos { get; set; }
        public DbSet<VersionContrato> VersionContratos { get; set; }
        public DbSet<Clausula> Clausulas { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }
        public DbSet<CitaRespuesta> CitaRespuestas { get; set; }
    }
}
