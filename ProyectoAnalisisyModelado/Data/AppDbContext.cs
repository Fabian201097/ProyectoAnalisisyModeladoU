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
	// SCRUM-26/27/29/30: tablas que ya existen en WellnessHub_Dev (no requieren migración).
	public DbSet<Actividad> Actividades => Set<Actividad>();
	public DbSet<Espacio> Espacios => Set<Espacio>();
	public DbSet<EstadoSesionActividad> EstadosSesionActividad => Set<EstadoSesionActividad>();
	public DbSet<SesionActividad> SesionesActividad => Set<SesionActividad>();
	public DbSet<SesionActividadColaborador> SesionesActividadColaborador => Set<SesionActividadColaborador>();
	public DbSet<EstadoInscripcionActividad> EstadosInscripcionActividad => Set<EstadoInscripcionActividad>();
	public DbSet<InscripcionActividad> InscripcionesActividad => Set<InscripcionActividad>();
	public DbSet<HistorialEstadoInscripcion> HistorialesEstadoInscripcion => Set<HistorialEstadoInscripcion>();
	public DbSet<EstadoCita> EstadosCita => Set<EstadoCita>();
	public DbSet<Servicio> Servicios => Set<Servicio>();
	public DbSet<Cita> Citas => Set<Cita>();
	public DbSet<HistorialEstadoCita> HistorialesEstadoCita => Set<HistorialEstadoCita>();
	public DbSet<Colaborador> Colaboradores => Set<Colaborador>();
	public DbSet<ColaboradorServicio> ColaboradoresServicio => Set<ColaboradorServicio>();
	public DbSet<HorarioColaborador> HorariosColaborador => Set<HorarioColaborador>();
	public DbSet<BloqueoHorario> BloqueosHorario => Set<BloqueoHorario>();
    public DbSet<TipoMedicionFisica> TiposMedicionFisica => Set<TipoMedicionFisica>();
    public DbSet<EstadoMetaFisica> EstadosMetaFisica => Set<EstadoMetaFisica>();
    public DbSet<RegistroProgresoFisico> RegistrosProgresoFisico => Set<RegistroProgresoFisico>();
    public DbSet<DetalleProgresoFisico> DetallesProgresoFisico => Set<DetalleProgresoFisico>();
    public DbSet<MetaFisica> MetasFisicas => Set<MetaFisica>();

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
			e.Property(x => x.PrecioAplicado).HasColumnType("decimal(10,2)");
			e.Property<DateTime>("FechaCreacion").HasDefaultValueSql("sysutcdatetime()");
			e.Property(x => x.FechaInicio).HasColumnType("date");
			e.Property(x => x.FechaVencimiento).HasColumnType("date");
			e.HasOne(x => x.Cliente).WithMany(x => x.ClienteMembresias).HasForeignKey(x => x.IdCliente);
			e.HasOne(x => x.TipoMembresia).WithMany().HasForeignKey(x => x.IdTipoMembresia);
			e.HasOne(x => x.EstadoMembresia).WithMany().HasForeignKey(x => x.IdEstadoMembresia);
		});

		// ---- SCRUM-26/27/29/30: tablas existentes de WellnessHub_Dev ----
		b.Entity<Actividad>(e => {
			e.ToTable("Actividad"); e.HasKey(x => x.ActividadId);
			e.Property(x => x.Nombre).HasMaxLength(120);
			e.Property(x => x.Descripcion).HasMaxLength(500);
		});
		b.Entity<Espacio>(e => {
			e.ToTable("Espacio"); e.HasKey(x => x.EspacioId);
			e.Property(x => x.Nombre).HasMaxLength(100);
			e.Property(x => x.Descripcion).HasMaxLength(300);
		});
		b.Entity<EstadoSesionActividad>(e => {
			e.ToTable("EstadoSesionActividad"); e.HasKey(x => x.EstadoSesionActividadId);
		});
		b.Entity<SesionActividad>(e => {
			e.ToTable("SesionActividad"); e.HasKey(x => x.SesionActividadId);
			e.Property(x => x.Observacion).HasMaxLength(500);
			e.HasOne(x => x.Actividad).WithMany().HasForeignKey(x => x.ActividadId);
			e.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.EstadoSesionActividadId);
			e.HasOne(x => x.Espacio).WithMany().HasForeignKey(x => x.EspacioId);
		});
		b.Entity<SesionActividadColaborador>(e => {
			e.ToTable("SesionActividadColaborador");
			e.HasKey(x => new { x.SesionActividadId, x.ColaboradorId });
			e.HasOne(x => x.Sesion).WithMany(x => x.Colaboradores).HasForeignKey(x => x.SesionActividadId);
		});
		b.Entity<EstadoInscripcionActividad>(e => {
			e.ToTable("EstadoInscripcionActividad"); e.HasKey(x => x.EstadoInscripcionActividadId);
		});
		b.Entity<InscripcionActividad>(e => {
			e.ToTable("InscripcionActividad"); e.HasKey(x => x.InscripcionActividadId);
			e.Property(x => x.Observacion).HasMaxLength(500);
			e.HasOne(x => x.Sesion).WithMany().HasForeignKey(x => x.SesionActividadId);
			e.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.EstadoInscripcionActividadId);
		});
		b.Entity<HistorialEstadoInscripcion>(e => {
			e.ToTable("HistorialEstadoInscripcion"); e.HasKey(x => x.HistorialEstadoInscripcionId);
			e.Property(x => x.UsuarioId).HasMaxLength(450);
			e.Property(x => x.Observacion).HasMaxLength(500);
		});
		b.Entity<EstadoCita>(e => {
			e.ToTable("EstadoCita"); e.HasKey(x => x.EstadoCitaId);
		});
		b.Entity<Servicio>(e => {
			e.ToTable("Servicio"); e.HasKey(x => x.ServicioId);
			e.Property(x => x.Precio).HasColumnType("decimal(10,2)");
		});
		b.Entity<Cita>(e => {
			e.ToTable("Cita"); e.HasKey(x => x.CitaId);
			e.Property(x => x.ObservacionCliente).HasMaxLength(500);
			e.Property(x => x.MotivoCancelacion).HasMaxLength(500);
			e.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.EstadoCitaId);
			e.HasOne(x => x.Servicio).WithMany().HasForeignKey(x => x.ServicioId);
		});
		b.Entity<HistorialEstadoCita>(e => {
			e.ToTable("HistorialEstadoCita"); e.HasKey(x => x.HistorialEstadoCitaId);
			e.Property(x => x.UsuarioId).HasMaxLength(450);
			e.Property(x => x.Observacion).HasMaxLength(500);
		});
		b.Entity<Colaborador>(e => {
			e.ToTable("Colaborador"); e.HasKey(x => x.ColaboradorId);
			e.Property(x => x.ColaboradorId).ValueGeneratedNever();
			e.Property(x => x.FechaIngreso).HasColumnType("date");
		});
		b.Entity<ColaboradorServicio>(e => {
			e.ToTable("ColaboradorServicio");
			e.HasKey(x => new { x.ColaboradorId, x.ServicioId });
			e.Property(x => x.FechaAsignacion).HasColumnType("date");
		});
		b.Entity<HorarioColaborador>(e => {
			e.ToTable("HorarioColaborador"); e.HasKey(x => x.HorarioColaboradorId);
			e.Property(x => x.VigenteDesde).HasColumnType("date");
			e.Property(x => x.VigenteHasta).HasColumnType("date");
		});
		b.Entity<BloqueoHorario>(e => {
			e.ToTable("BloqueoHorario"); e.HasKey(x => x.BloqueoHorarioId);
			e.Property(x => x.Motivo).HasMaxLength(250);
		});
        
        b.Entity<TipoMedicionFisica>(e => {
            e.ToTable("TipoMedicionFisica"); e.HasKey(x => x.TipoMedicionFisicaId);
            e.Property(x => x.Codigo).HasMaxLength(30).IsUnicode(false);
            e.Property(x => x.Nombre).HasMaxLength(100);
            e.Property(x => x.UnidadMedida).HasMaxLength(20);
        });
        b.Entity<EstadoMetaFisica>(e => {
            e.ToTable("EstadoMetaFisica"); e.HasKey(x => x.EstadoMetaFisicaId);
            e.Property(x => x.Codigo).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.Nombre).HasMaxLength(50);
        });
        b.Entity<RegistroProgresoFisico>(e => {
            e.ToTable("RegistroProgresoFisico"); e.HasKey(x => x.RegistroProgresoFisicoId);
            e.Property(x => x.FechaRegistro).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.UsuarioId).HasMaxLength(450);
            e.Property(x => x.Observacion).HasMaxLength(1000);
            e.HasMany(x => x.Detalles).WithOne(x => x.Registro).HasForeignKey(x => x.RegistroProgresoFisicoId);
        });
        b.Entity<DetalleProgresoFisico>(e => {
            e.ToTable("DetalleProgresoFisico"); e.HasKey(x => new { x.RegistroProgresoFisicoId, x.TipoMedicionFisicaId });
            e.Property(x => x.Valor).HasColumnType("decimal(10,3)");
            e.HasOne(x => x.TipoMedicion).WithMany().HasForeignKey(x => x.TipoMedicionFisicaId);
        });
        b.Entity<MetaFisica>(e => {
            e.ToTable("MetaFisica"); e.HasKey(x => x.MetaFisicaId);
            e.Property(x => x.ValorObjetivo).HasColumnType("decimal(10,3)");
            e.Property(x => x.FechaInicio).HasColumnType("date").HasDefaultValueSql("CONVERT(date,getdate())");
            e.Property(x => x.FechaObjetivo).HasColumnType("date");
            e.Property(x => x.FechaCumplimiento).HasColumnType("date");
            e.Property(x => x.FechaCreacion).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.UsuarioId).HasMaxLength(450);
            e.Property(x => x.Observacion).HasMaxLength(500);
            e.HasOne(x => x.TipoMedicion).WithMany().HasForeignKey(x => x.TipoMedicionFisicaId);
            e.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.EstadoMetaFisicaId);
        });
    }
}
