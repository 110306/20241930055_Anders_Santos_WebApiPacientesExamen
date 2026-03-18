namespace PacientesApi.Data
{
    using Microsoft.EntityFrameworkCore;
    using PacientesApi.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
    }
}
