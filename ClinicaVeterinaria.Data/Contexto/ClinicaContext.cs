using ClinicaVeterinaria.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Data.Contexto;

public class ClinicaContext : DbContext
{
    public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
    {
    }

    public DbSet<Tutor> Tutores { get; set; }
    public DbSet<Animal> Animais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>()
            .Property(a => a.Peso)
            .HasPrecision(6, 2);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Tutor)
            .WithMany(t => t.Animais)
            .HasForeignKey(a => a.TutorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
