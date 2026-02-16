using Microsoft.EntityFrameworkCore;

namespace VacunacionCOVID.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<TipoVacuna> TipoVacunas { get; set; }
        public DbSet<Sintoma> Sintomas { get; set; }
        public DbSet<PersonaSintoma> PersonaSintomas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =============================
            // TABLA INTERMEDIA MANY-TO-MANY
            // =============================
            modelBuilder.Entity<PersonaSintoma>()
                .HasKey(ps => new { ps.PersonaId, ps.SintomaId });

            modelBuilder.Entity<PersonaSintoma>()
                .HasOne(ps => ps.Persona)
                .WithMany(p => p.PersonaSintomas)
                .HasForeignKey(ps => ps.PersonaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PersonaSintoma>()
                .HasOne(ps => ps.Sintoma)
                .WithMany(s => s.PersonaSintomas)
                .HasForeignKey(ps => ps.SintomaId)
                .OnDelete(DeleteBehavior.Cascade);

            // =============================
            // RELACION PERSONA → TIPOVACUNA
            // =============================
            modelBuilder.Entity<Persona>()
                .HasOne(p => p.TipoVacuna)
                .WithMany()
                .HasForeignKey(p => p.TipoVacunaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}