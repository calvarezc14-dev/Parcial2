using Microsoft.EntityFrameworkCore;
using Parcial2.Models;

namespace Parcial2.Data
{
    public class TriajeDbContext : DbContext
    {
        public TriajeDbContext(DbContextOptions<TriajeDbContext> options) : base(options) { }

        public DbSet<Paciente> Pacientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Paciente>()
                .Property(p => p.Estado)
                .HasConversion<string>();
        }
    }
}