using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;

namespace ProyectoAnalisisyModelado.Data
{
    public partial class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }


        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<TipoMembresia> TiposMembresia { get; set; }

        public DbSet<EstadoMembresia> EstadosMembresia { get; set; }

        public DbSet<ClienteMembresia> ClienteMembresias { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Configuración de Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("Clientes");

                entity.HasKey(e => e.IdCliente);

                entity.Property(e => e.IdCliente)
                    .HasColumnName("idCliente");

                entity.Property(e => e.NombreCliente)
                    .HasColumnName("nombreCliente")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.ApellidosCliente)
                    .HasColumnName("apellidosCliente")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.CorreoCliente)
                    .HasColumnName("correoCliente")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.TelefonoCliente)
                    .HasColumnName("telefonoCliente")
                    .HasMaxLength(20);

                entity.Property(e => e.FechaNacimientoCliente)
                    .HasColumnName("fechaNacimientoCliente");

                entity.Property(e => e.GeneroCliente)
                    .HasColumnName("generoCliente")
                    .HasMaxLength(20);

                entity.Property(e => e.DireccionCliente)
                    .HasColumnName("direccionCliente")
                    .HasMaxLength(200);

                entity.Property(e => e.CuentaActiva)
                    .HasColumnName("cuentaActiva")
                    .HasDefaultValue(true);

                entity.Property(e => e.IdUsuario)
                    .HasColumnName("IdUsuario")
                    .HasMaxLength(450)
                    .IsRequired();

                entity.HasOne(e => e.Usuario)
                    .WithOne()
                    .HasForeignKey<Cliente>(e => e.IdUsuario)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.IdUsuario)
                    .IsUnique();
            });


            // Configuración de TipoMembresia
            modelBuilder.Entity<TipoMembresia>(entity =>
            {
                entity.ToTable("TiposMembresia");

                entity.HasKey(e => e.IdTipoMembresia);

                entity.Property(e => e.IdTipoMembresia)
                    .HasColumnName("idTipoMembresia");

                entity.Property(e => e.NombreMembresia)
                    .HasColumnName("nombreMembresia")
                    .HasMaxLength(25)
                    .IsRequired();

                entity.Property(e => e.DescripcionMembresia)
                    .HasColumnName("descripcionMembresia")
                    .HasMaxLength(200);

                entity.Property(e => e.Precio)
                    .HasColumnName("precio")
                    .HasColumnType("decimal(10,2)");
            });


            // Configuración de EstadoMembresia
            modelBuilder.Entity<EstadoMembresia>(entity =>
            {
                entity.ToTable("EstadosMembresia");

                entity.HasKey(e => e.IdEstadoMembresia);

                entity.Property(e => e.IdEstadoMembresia)
                    .HasColumnName("idEstadoMembresia");

                entity.Property(e => e.NombreEstado)
                    .HasColumnName("nombreEstado")
                    .HasMaxLength(30)
                    .IsRequired();
            });


            // Configuración de ClienteMembresia
            modelBuilder.Entity<ClienteMembresia>(entity =>
            {
                entity.ToTable("ClienteMembresia");

                entity.HasKey(e => e.IdClienteMembresia);

                entity.Property(e => e.IdClienteMembresia)
                    .HasColumnName("idClienteMembresia");

                entity.Property(e => e.IdCliente)
                    .HasColumnName("idCliente");

                entity.Property(e => e.IdTipoMembresia)
                    .HasColumnName("idTipoMembresia");

                entity.Property(e => e.IdEstadoMembresia)
                    .HasColumnName("idEstadoMembresia");

                entity.Property(e => e.FechaInicio)
                    .HasColumnName("fechaInicio");

                entity.Property(e => e.FechaVencimiento)
                    .HasColumnName("fechaVencimiento");


                // Cliente -> ClienteMembresia
                entity.HasOne(e => e.Cliente)
                    .WithMany(e => e.ClienteMembresias)
                    .HasForeignKey(e => e.IdCliente)
                    .OnDelete(DeleteBehavior.Restrict);


                // TipoMembresia -> ClienteMembresia
                entity.HasOne(e => e.TipoMembresia)
                    .WithMany(e => e.ClienteMembresias)
                    .HasForeignKey(e => e.IdTipoMembresia)
                    .OnDelete(DeleteBehavior.Restrict);


                // EstadoMembresia -> ClienteMembresia
                entity.HasOne(e => e.EstadoMembresia)
                    .WithMany(e => e.ClienteMembresias)
                    .HasForeignKey(e => e.IdEstadoMembresia)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}