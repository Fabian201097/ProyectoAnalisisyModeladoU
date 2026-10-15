using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;
namespace ProyectoAnalisisyModelado.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<TipoMembresia> TiposMembresia => Set<TipoMembresia>();
    public DbSet<EstadoMembresia> EstadosMembresia => Set<EstadoMembresia>();
    public DbSet<ClienteMembresia> ClienteMembresias => Set<ClienteMembresia>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Persona>(e => {
            e.ToTable("Persona"); e.HasKey(x => x.PersonaId);
            e.Property(x => x.UsuarioId).HasMaxLength(450);
            e.Property(x => x.NumeroIdentificacion).HasMaxLength(30);
            e.Property(x => x.Nombre).HasMaxLength(80);
            e.Property(x => x.PrimerApellido).HasMaxLength(80);
            e.Property(x => x.SegundoApellido).HasMaxLength(80);
            e.Property(x => x.Telefono).HasMaxLength(25);
            e.Property(x => x.FechaNacimiento).HasColumnType("date");
        });
        b.Entity<Cliente>(e => {
            e.ToTable("Cliente"); e.HasKey(x => x.IdCliente);
            e.Property(x => x.IdCliente).HasColumnName("ClienteId").ValueGeneratedNever();
            e.Property(x => x.CuentaActiva).HasColumnName("Activo");
            e.Property<DateTime>("FechaRegistro").HasColumnType("date");
            e.Ignore(x => x.IdUsuario); e.Ignore(x => x.NombreCliente);
            e.Ignore(x => x.ApellidosCliente); e.Ignore(x => x.CorreoCliente);
            e.Ignore(x => x.TelefonoCliente); e.Ignore(x => x.FechaNacimientoCliente);
            e.Ignore(x => x.GeneroCliente); e.Ignore(x => x.DireccionCliente);
            e.HasOne<Persona>().WithOne().HasForeignKey<Cliente>(x => x.IdCliente).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<TipoMembresia>(e => {
            e.ToTable("PlanMembresia"); e.HasKey(x => x.IdTipoMembresia);
            e.Property(x => x.IdTipoMembresia).HasColumnName("PlanMembresiaId");
            e.Property(x => x.NombreMembresia).HasColumnName("Nombre");
            e.Property(x => x.DescripcionMembresia).HasColumnName("Descripcion");
            e.Ignore(x => x.ClienteMembresias);
        });
        b.Entity<EstadoMembresia>(e => {
            e.ToTable("EstadoMembresia"); e.HasKey(x => x.IdEstadoMembresia);
            e.Property(x => x.IdEstadoMembresia).HasColumnName("EstadoMembresiaId");
            e.Property(x => x.NombreEstado).HasColumnName("Nombre");
            e.Ignore(x => x.ClienteMembresias);
        });
        b.Entity<ClienteMembresia>(e => {
            e.ToTable("MembresiaCliente"); e.HasKey(x => x.IdClienteMembresia);
            e.Property(x => x.IdClienteMembresia).HasColumnName("MembresiaClienteId");
            e.Property(x => x.IdCliente).HasColumnName("ClienteId");
            e.Property(x => x.IdTipoMembresia).HasColumnName("PlanMembresiaId");
            e.Property(x => x.IdEstadoMembresia).HasColumnName("EstadoMembresiaId");
            e.Property(x => x.FechaInicio).HasColumnType("date");
            e.Property(x => x.FechaVencimiento).HasColumnType("date");
            e.HasOne(x => x.Cliente).WithMany(x => x.ClienteMembresias).HasForeignKey(x => x.IdCliente);
            e.HasOne(x => x.TipoMembresia).WithMany().HasForeignKey(x => x.IdTipoMembresia);
            e.HasOne(x => x.EstadoMembresia).WithMany().HasForeignKey(x => x.IdEstadoMembresia);
        });
    }
}
