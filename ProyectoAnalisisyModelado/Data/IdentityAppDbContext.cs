using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;

namespace ProyectoAnalisisyModelado.Data;

public class IdentityAppDbContext : IdentityDbContext
{
    public IdentityAppDbContext(DbContextOptions<IdentityAppDbContext> options)
        : base(options) { }

    public DbSet<PerfilInstructor> PerfilesInstructor => Set<PerfilInstructor>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // IMPORTANTE: conserva las tablas y claves de Identity.

        builder.Entity<PerfilInstructor>(entity =>
        {
            entity.ToTable("PerfilInstructor", "dbo");
            entity.HasKey(x => x.UsuarioId);
            entity.Property(x => x.UsuarioId).HasMaxLength(450).ValueGeneratedNever();
            entity.Property(x => x.Especialidad).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Certificaciones).HasMaxLength(2000);
            entity.Property(x => x.FotoMime).HasMaxLength(30);
            entity.Property(x => x.FotoBytes).HasColumnType("varbinary(max)");
            entity.Property(x => x.FechaActualizacion).HasColumnType("datetime2");

            entity.HasOne<IdentityUser>().WithOne()
                .HasForeignKey<PerfilInstructor>(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
