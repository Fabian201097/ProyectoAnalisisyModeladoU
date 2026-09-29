using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models.Database;

namespace ProyectoAnalisisyModelado.Data;

public partial class WellnessHubContext : DbContext
{
    public WellnessHubContext(DbContextOptions<WellnessHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actividad> Actividads { get; set; }

    public virtual DbSet<AntecedenteSalud> AntecedenteSaluds { get; set; }

    public virtual DbSet<AsistenciaActividad> AsistenciaActividads { get; set; }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<BloqueoHorario> BloqueoHorarios { get; set; }

    public virtual DbSet<CanalNotificacion> CanalNotificacions { get; set; }

    public virtual DbSet<CategoriaProducto> CategoriaProductos { get; set; }

    public virtual DbSet<CategoriaRecurso> CategoriaRecursos { get; set; }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Colaborador> Colaboradors { get; set; }

    public virtual DbSet<ColaboradorEspecialidad> ColaboradorEspecialidads { get; set; }

    public virtual DbSet<ColaboradorServicio> ColaboradorServicios { get; set; }

    public virtual DbSet<ConsultaAsignacion> ConsultaAsignacions { get; set; }

    public virtual DbSet<Consultum> Consulta { get; set; }

    public virtual DbSet<DetalleFactura> DetalleFacturas { get; set; }

    public virtual DbSet<DetalleFacturaMembresium> DetalleFacturaMembresia { get; set; }

    public virtual DbSet<DetalleFacturaProducto> DetalleFacturaProductos { get; set; }

    public virtual DbSet<DetalleFacturaServicio> DetalleFacturaServicios { get; set; }

    public virtual DbSet<DetallePlanNutricional> DetallePlanNutricionals { get; set; }

    public virtual DbSet<DetalleProgresoFisico> DetalleProgresoFisicos { get; set; }

    public virtual DbSet<Espacio> Espacios { get; set; }

    public virtual DbSet<Especialidad> Especialidads { get; set; }

    public virtual DbSet<EstadoCitum> EstadoCita { get; set; }

    public virtual DbSet<EstadoConsultum> EstadoConsulta { get; set; }

    public virtual DbSet<EstadoEnvioNotificacion> EstadoEnvioNotificacions { get; set; }

    public virtual DbSet<EstadoFactura> EstadoFacturas { get; set; }

    public virtual DbSet<EstadoInscripcionActividad> EstadoInscripcionActividads { get; set; }

    public virtual DbSet<EstadoMembresium> EstadoMembresia { get; set; }

    public virtual DbSet<EstadoMetaFisica> EstadoMetaFisicas { get; set; }

    public virtual DbSet<EstadoPago> EstadoPagos { get; set; }

    public virtual DbSet<EstadoPlanNutricional> EstadoPlanNutricionals { get; set; }

    public virtual DbSet<EstadoRecurso> EstadoRecursos { get; set; }

    public virtual DbSet<EstadoSesionActividad> EstadoSesionActividads { get; set; }

    public virtual DbSet<EvaluacionActividad> EvaluacionActividads { get; set; }

    public virtual DbSet<EvaluacionCitum> EvaluacionCita { get; set; }

    public virtual DbSet<ExpedienteSalud> ExpedienteSaluds { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<HistorialEstadoCitum> HistorialEstadoCita { get; set; }

    public virtual DbSet<HistorialEstadoConsultum> HistorialEstadoConsulta { get; set; }

    public virtual DbSet<HistorialEstadoInscripcion> HistorialEstadoInscripcions { get; set; }

    public virtual DbSet<HistorialEstadoMembresium> HistorialEstadoMembresia { get; set; }

    public virtual DbSet<HistorialEstadoPlanNutricional> HistorialEstadoPlanNutricionals { get; set; }

    public virtual DbSet<HistorialEstadoRecurso> HistorialEstadoRecursos { get; set; }

    public virtual DbSet<HorarioColaborador> HorarioColaboradors { get; set; }

    public virtual DbSet<InscripcionActividad> InscripcionActividads { get; set; }

    public virtual DbSet<MembresiaCliente> MembresiaClientes { get; set; }

    public virtual DbSet<MensajeConsultum> MensajeConsulta { get; set; }

    public virtual DbSet<MetaFisica> MetaFisicas { get; set; }

    public virtual DbSet<MetodoPago> MetodoPagos { get; set; }

    public virtual DbSet<MovimientoInventario> MovimientoInventarios { get; set; }

    public virtual DbSet<NotaExpedienteSalud> NotaExpedienteSaluds { get; set; }

    public virtual DbSet<Notificacion> Notificacions { get; set; }

    public virtual DbSet<NotificacionEnvio> NotificacionEnvios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<PagoFactura> PagoFacturas { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<PlanMembresiaServicio> PlanMembresiaServicios { get; set; }

    public virtual DbSet<PlanMembresium> PlanMembresia { get; set; }

    public virtual DbSet<PlanNutricional> PlanNutricionals { get; set; }

    public virtual DbSet<PlanNutricionalComidum> PlanNutricionalComida { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Promocion> Promocions { get; set; }

    public virtual DbSet<PromocionAplicadaMembresium> PromocionAplicadaMembresia { get; set; }

    public virtual DbSet<Recurso> Recursos { get; set; }

    public virtual DbSet<RegistroProgresoFisico> RegistroProgresoFisicos { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<SesionActividad> SesionActividads { get; set; }

    public virtual DbSet<SesionActividadColaborador> SesionActividadColaboradors { get; set; }

    public virtual DbSet<TiempoComidum> TiempoComida { get; set; }

    public virtual DbSet<TipoAccionAuditorium> TipoAccionAuditoria { get; set; }

    public virtual DbSet<TipoAntecedenteSalud> TipoAntecedenteSaluds { get; set; }

    public virtual DbSet<TipoDescuento> TipoDescuentos { get; set; }

    public virtual DbSet<TipoIdentificacion> TipoIdentificacions { get; set; }

    public virtual DbSet<TipoMedicionFisica> TipoMedicionFisicas { get; set; }

    public virtual DbSet<TipoMovimientoInventario> TipoMovimientoInventarios { get; set; }

    public virtual DbSet<TipoNotificacion> TipoNotificacions { get; set; }

    public virtual DbSet<TipoRecurso> TipoRecursos { get; set; }

    public virtual DbSet<UnidadMedidum> UnidadMedida { get; set; }

    public virtual DbSet<VwAuditoriaDetalle> VwAuditoriaDetalles { get; set; }

    public virtual DbSet<VwBibliotecaPublicadum> VwBibliotecaPublicada { get; set; }

    public virtual DbSet<VwConsultaSeguimiento> VwConsultaSeguimientos { get; set; }

    public virtual DbSet<VwEvaluacionesCita> VwEvaluacionesCitas { get; set; }

    public virtual DbSet<VwEvolucionFisica> VwEvolucionFisicas { get; set; }

    public virtual DbSet<VwExistenciaProducto> VwExistenciaProductos { get; set; }

    public virtual DbSet<VwFacturaSaldo> VwFacturaSaldos { get; set; }

    public virtual DbSet<VwNotificacionesUsuario> VwNotificacionesUsuarios { get; set; }

    public virtual DbSet<VwPlanNutricionalDetalle> VwPlanNutricionalDetalles { get; set; }

    public virtual DbSet<VwPromocionesPlane> VwPromocionesPlanes { get; set; }

    public virtual DbSet<VwSesionActividadCupo> VwSesionActividadCupos { get; set; }

    public virtual DbSet<VwValoracionColaborador> VwValoracionColaboradors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actividad>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<AntecedenteSalud>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Vigente).HasDefaultValue(true);

            entity.HasOne(d => d.ExpedienteSalud).WithMany(p => p.AntecedenteSaluds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AntecedenteSalud_Expediente");

            entity.HasOne(d => d.TipoAntecedenteSalud).WithMany(p => p.AntecedenteSaluds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AntecedenteSalud_Tipo");
        });

        modelBuilder.Entity<AsistenciaActividad>(entity =>
        {
            entity.Property(e => e.InscripcionActividadId).ValueGeneratedNever();
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.InscripcionActividad).WithOne(p => p.AsistenciaActividad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsistenciaActividad_Inscripcion");
        });

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.Property(e => e.FechaEvento).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Persona).WithMany(p => p.Auditoria).HasConstraintName("FK_Auditoria_Persona");

            entity.HasOne(d => d.TipoAccionAuditoria).WithMany(p => p.Auditoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Auditoria_TipoAccion");
        });

        modelBuilder.Entity<BloqueoHorario>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Colaborador).WithMany(p => p.BloqueoHorarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloqueoHorario_Colaborador");
        });

        modelBuilder.Entity<CanalNotificacion>(entity =>
        {
            entity.Property(e => e.CanalNotificacionId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<CategoriaProducto>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<CategoriaRecurso>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Citum>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Cita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cita_Cliente");

            entity.HasOne(d => d.EstadoCita).WithMany(p => p.Cita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cita_EstadoCita");

            entity.HasOne(d => d.ColaboradorServicio).WithMany(p => p.Cita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cita_ColaboradorServicio");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(e => e.ClienteId).ValueGeneratedNever();
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(CONVERT([date],getdate()))");

            entity.HasOne(d => d.ClienteNavigation).WithOne(p => p.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cliente_Persona");
        });

        modelBuilder.Entity<Colaborador>(entity =>
        {
            entity.Property(e => e.ColaboradorId).ValueGeneratedNever();
            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(d => d.ColaboradorNavigation).WithOne(p => p.Colaborador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Colaborador_Persona");
        });

        modelBuilder.Entity<ColaboradorEspecialidad>(entity =>
        {
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(CONVERT([date],getdate()))");

            entity.HasOne(d => d.Colaborador).WithMany(p => p.ColaboradorEspecialidads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ColaboradorEspecialidad_Colaborador");

            entity.HasOne(d => d.Especialidad).WithMany(p => p.ColaboradorEspecialidads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ColaboradorEspecialidad_Especialidad");
        });

        modelBuilder.Entity<ColaboradorServicio>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(CONVERT([date],getdate()))");

            entity.HasOne(d => d.Colaborador).WithMany(p => p.ColaboradorServicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ColaboradorServicio_Colaborador");

            entity.HasOne(d => d.Servicio).WithMany(p => p.ColaboradorServicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ColaboradorServicio_Servicio");
        });

        modelBuilder.Entity<ConsultaAsignacion>(entity =>
        {
            entity.HasIndex(e => e.ConsultaId, "UX_ConsultaAsignacion_Activa")
                .IsUnique()
                .HasFilter("([FechaFin] IS NULL)");

            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Colaborador).WithMany(p => p.ConsultaAsignacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsultaAsignacion_Colaborador");

            entity.HasOne(d => d.Consulta).WithOne(p => p.ConsultaAsignacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsultaAsignacion_Consulta");
        });

        modelBuilder.Entity<Consultum>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Consulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulta_Cliente");

            entity.HasOne(d => d.EstadoConsulta).WithMany(p => p.Consulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulta_Estado");
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.Property(e => e.TotalLinea).HasComputedColumnSql("(([Cantidad]*[PrecioUnitario]-[DescuentoMonto])+[ImpuestoMonto])", true);

            entity.HasOne(d => d.Factura).WithMany(p => p.DetalleFacturas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFactura_Factura");
        });

        modelBuilder.Entity<DetalleFacturaMembresium>(entity =>
        {
            entity.Property(e => e.DetalleFacturaId).ValueGeneratedNever();

            entity.HasOne(d => d.DetalleFactura).WithOne(p => p.DetalleFacturaMembresium)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaMembresia_Detalle");

            entity.HasOne(d => d.MembresiaCliente).WithMany(p => p.DetalleFacturaMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaMembresia_Membresia");
        });

        modelBuilder.Entity<DetalleFacturaProducto>(entity =>
        {
            entity.Property(e => e.DetalleFacturaId).ValueGeneratedNever();

            entity.HasOne(d => d.DetalleFactura).WithOne(p => p.DetalleFacturaProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaProducto_Detalle");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleFacturaProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaProducto_Producto");
        });

        modelBuilder.Entity<DetalleFacturaServicio>(entity =>
        {
            entity.Property(e => e.DetalleFacturaId).ValueGeneratedNever();

            entity.HasOne(d => d.DetalleFactura).WithOne(p => p.DetalleFacturaServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaServicio_Detalle");

            entity.HasOne(d => d.Servicio).WithMany(p => p.DetalleFacturaServicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleFacturaServicio_Servicio");
        });

        modelBuilder.Entity<DetallePlanNutricional>(entity =>
        {
            entity.Property(e => e.OrdenVisual).HasDefaultValue((short)1);

            entity.HasOne(d => d.PlanNutricionalComida).WithMany(p => p.DetallePlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallePlanNutricional_Comida");
        });

        modelBuilder.Entity<DetalleProgresoFisico>(entity =>
        {
            entity.HasOne(d => d.RegistroProgresoFisico).WithMany(p => p.DetalleProgresoFisicos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleProgresoFisico_Registro");

            entity.HasOne(d => d.TipoMedicionFisica).WithMany(p => p.DetalleProgresoFisicos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleProgresoFisico_Tipo");
        });

        modelBuilder.Entity<Espacio>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoCitum>(entity =>
        {
            entity.Property(e => e.EstadoCitaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoConsultum>(entity =>
        {
            entity.Property(e => e.EstadoConsultaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoEnvioNotificacion>(entity =>
        {
            entity.Property(e => e.EstadoEnvioNotificacionId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoFactura>(entity =>
        {
            entity.Property(e => e.EstadoFacturaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoInscripcionActividad>(entity =>
        {
            entity.Property(e => e.EstadoInscripcionActividadId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoMembresium>(entity =>
        {
            entity.Property(e => e.EstadoMembresiaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoMetaFisica>(entity =>
        {
            entity.Property(e => e.EstadoMetaFisicaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoPago>(entity =>
        {
            entity.Property(e => e.EstadoPagoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoPlanNutricional>(entity =>
        {
            entity.Property(e => e.EstadoPlanNutricionalId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoRecurso>(entity =>
        {
            entity.Property(e => e.EstadoRecursoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EstadoSesionActividad>(entity =>
        {
            entity.Property(e => e.EstadoSesionActividadId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<EvaluacionActividad>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaEvaluacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.InscripcionActividad).WithOne(p => p.EvaluacionActividad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EvaluacionActividad_Inscripcion");
        });

        modelBuilder.Entity<EvaluacionCitum>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaEvaluacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cita).WithOne(p => p.EvaluacionCitum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EvaluacionCita_Cita");
        });

        modelBuilder.Entity<ExpedienteSalud>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaApertura).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithOne(p => p.ExpedienteSalud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExpedienteSalud_Cliente");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FechaEmision).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NumeroFactura).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[SeqNumeroFactura])");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Facturas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Cliente");

            entity.HasOne(d => d.EstadoFactura).WithMany(p => p.Facturas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Estado");
        });

        modelBuilder.Entity<HistorialEstadoCitum>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cita).WithMany(p => p.HistorialEstadoCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoCita_Cita");

            entity.HasOne(d => d.EstadoCita).WithMany(p => p.HistorialEstadoCita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoCita_Estado");
        });

        modelBuilder.Entity<HistorialEstadoConsultum>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Consulta).WithMany(p => p.HistorialEstadoConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoConsulta_Consulta");

            entity.HasOne(d => d.EstadoConsulta).WithMany(p => p.HistorialEstadoConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoConsulta_Estado");
        });

        modelBuilder.Entity<HistorialEstadoInscripcion>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.EstadoInscripcionActividad).WithMany(p => p.HistorialEstadoInscripcions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialInscripcion_Estado");

            entity.HasOne(d => d.InscripcionActividad).WithMany(p => p.HistorialEstadoInscripcions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialInscripcion_Inscripcion");
        });

        modelBuilder.Entity<HistorialEstadoMembresium>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.EstadoMembresia).WithMany(p => p.HistorialEstadoMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoMembresia_Estado");

            entity.HasOne(d => d.MembresiaCliente).WithMany(p => p.HistorialEstadoMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoMembresia_Membresia");
        });

        modelBuilder.Entity<HistorialEstadoPlanNutricional>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.EstadoPlanNutricional).WithMany(p => p.HistorialEstadoPlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialPlanNutricional_Estado");

            entity.HasOne(d => d.PlanNutricional).WithMany(p => p.HistorialEstadoPlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialPlanNutricional_Plan");
        });

        modelBuilder.Entity<HistorialEstadoRecurso>(entity =>
        {
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.EstadoRecurso).WithMany(p => p.HistorialEstadoRecursos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoRecurso_Estado");

            entity.HasOne(d => d.Recurso).WithMany(p => p.HistorialEstadoRecursos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoRecurso_Recurso");
        });

        modelBuilder.Entity<HorarioColaborador>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(d => d.Colaborador).WithMany(p => p.HorarioColaboradors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HorarioColaborador_Colaborador");
        });

        modelBuilder.Entity<InscripcionActividad>(entity =>
        {
            entity.Property(e => e.FechaInscripcion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.InscripcionActividads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InscripcionActividad_Cliente");

            entity.HasOne(d => d.EstadoInscripcionActividad).WithMany(p => p.InscripcionActividads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InscripcionActividad_Estado");

            entity.HasOne(d => d.SesionActividad).WithMany(p => p.InscripcionActividads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InscripcionActividad_Sesion");
        });

        modelBuilder.Entity<MembresiaCliente>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.MembresiaClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MembresiaCliente_Cliente");

            entity.HasOne(d => d.EstadoMembresia).WithMany(p => p.MembresiaClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MembresiaCliente_Estado");

            entity.HasOne(d => d.MembresiaAnterior).WithMany(p => p.InverseMembresiaAnterior).HasConstraintName("FK_MembresiaCliente_Anterior");

            entity.HasOne(d => d.PlanMembresia).WithMany(p => p.MembresiaClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MembresiaCliente_Plan");
        });

        modelBuilder.Entity<MensajeConsultum>(entity =>
        {
            entity.Property(e => e.FechaMensaje).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.AutorPersona).WithMany(p => p.MensajeConsulta).HasConstraintName("FK_MensajeConsulta_Persona");

            entity.HasOne(d => d.Consulta).WithMany(p => p.MensajeConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MensajeConsulta_Consulta");
        });

        modelBuilder.Entity<MetaFisica>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FechaInicio).HasDefaultValueSql("(CONVERT([date],getdate()))");

            entity.HasOne(d => d.Cliente).WithMany(p => p.MetaFisicas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MetaFisica_Cliente");

            entity.HasOne(d => d.EstadoMetaFisica).WithMany(p => p.MetaFisicas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MetaFisica_Estado");

            entity.HasOne(d => d.TipoMedicionFisica).WithMany(p => p.MetaFisicas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MetaFisica_TipoMedicion");
        });

        modelBuilder.Entity<MetodoPago>(entity =>
        {
            entity.Property(e => e.MetodoPagoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientoInventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoInventario_Producto");

            entity.HasOne(d => d.TipoMovimientoInventario).WithMany(p => p.MovimientoInventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoInventario_Tipo");
        });

        modelBuilder.Entity<NotaExpedienteSalud>(entity =>
        {
            entity.Property(e => e.FechaNota).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Colaborador).WithMany(p => p.NotaExpedienteSaluds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotaExpedienteSalud_Colaborador");

            entity.HasOne(d => d.ExpedienteSalud).WithMany(p => p.NotaExpedienteSaluds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotaExpedienteSalud_Expediente");
        });

        modelBuilder.Entity<Notificacion>(entity =>
        {
            entity.HasIndex(e => e.FechaProgramada, "IX_Notificacion_Programada").HasFilter("([FechaProgramada] IS NOT NULL AND [Activa]=(1))");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Persona).WithMany(p => p.Notificacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacion_Persona");

            entity.HasOne(d => d.TipoNotificacion).WithMany(p => p.Notificacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacion_Tipo");
        });

        modelBuilder.Entity<NotificacionEnvio>(entity =>
        {
            entity.HasOne(d => d.CanalNotificacion).WithMany(p => p.NotificacionEnvios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificacionEnvio_Canal");

            entity.HasOne(d => d.EstadoEnvioNotificacion).WithMany(p => p.NotificacionEnvios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificacionEnvio_Estado");

            entity.HasOne(d => d.Notificacion).WithMany(p => p.NotificacionEnvios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificacionEnvio_Notificacion");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Cliente");

            entity.HasOne(d => d.EstadoPago).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Estado");

            entity.HasOne(d => d.MetodoPago).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Metodo");
        });

        modelBuilder.Entity<PagoFactura>(entity =>
        {
            entity.Property(e => e.FechaAplicacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Factura).WithMany(p => p.PagoFacturas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PagoFactura_Factura");

            entity.HasOne(d => d.Pago).WithMany(p => p.PagoFacturas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PagoFactura_Pago");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasIndex(e => e.UsuarioId, "UX_Persona_UsuarioId")
                .IsUnique()
                .HasFilter("([UsuarioId] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.TipoIdentificacion).WithMany(p => p.Personas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Persona_TipoIdentificacion");
        });

        modelBuilder.Entity<PlanMembresiaServicio>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(d => d.PlanMembresia).WithMany(p => p.PlanMembresiaServicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanMembresiaServicio_Plan");

            entity.HasOne(d => d.Servicio).WithMany(p => p.PlanMembresiaServicios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanMembresiaServicio_Servicio");
        });

        modelBuilder.Entity<PlanMembresium>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<PlanNutricional>(entity =>
        {
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.PlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanNutricional_Cliente");

            entity.HasOne(d => d.EstadoPlanNutricional).WithMany(p => p.PlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanNutricional_Estado");

            entity.HasOne(d => d.Nutricionista).WithMany(p => p.PlanNutricionals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanNutricional_Nutricionista");

            entity.HasOne(d => d.PlanAnterior).WithMany(p => p.InversePlanAnterior).HasConstraintName("FK_PlanNutricional_Anterior");
        });

        modelBuilder.Entity<PlanNutricionalComidum>(entity =>
        {
            entity.HasOne(d => d.PlanNutricional).WithMany(p => p.PlanNutricionalComida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanNutricionalComida_Plan");

            entity.HasOne(d => d.TiempoComida).WithMany(p => p.PlanNutricionalComida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlanNutricionalComida_Tiempo");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.Productos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Categoria");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.Productos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_UnidadMedida");
        });

        modelBuilder.Entity<Promocion>(entity =>
        {
            entity.ToTable("Promocion", tb => tb.HasTrigger("TR_Promocion_ValidarDescuento"));

            entity.HasIndex(e => e.Codigo, "UX_Promocion_Codigo")
                .IsUnique()
                .HasFilter("([Codigo] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.TipoDescuento).WithMany(p => p.Promocions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promocion_TipoDescuento");

            entity.HasMany(d => d.PlanMembresia).WithMany(p => p.Promocions)
                .UsingEntity<Dictionary<string, object>>(
                    "PromocionPlanMembresium",
                    r => r.HasOne<PlanMembresium>().WithMany()
                        .HasForeignKey("PlanMembresiaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PromocionPlan_Plan"),
                    l => l.HasOne<Promocion>().WithMany()
                        .HasForeignKey("PromocionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PromocionPlan_Promocion"),
                    j =>
                    {
                        j.HasKey("PromocionId", "PlanMembresiaId");
                        j.ToTable("PromocionPlanMembresia");
                        j.HasIndex(new[] { "PlanMembresiaId", "PromocionId" }, "IX_PromocionPlan_Plan");
                    });
        });

        modelBuilder.Entity<PromocionAplicadaMembresium>(entity =>
        {
            entity.Property(e => e.FechaAplicacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.MembresiaCliente).WithMany(p => p.PromocionAplicadaMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionAplicada_Membresia");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionAplicadaMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionAplicada_Promocion");
        });

        modelBuilder.Entity<Recurso>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.AutorColaborador).WithMany(p => p.Recursos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recurso_Colaborador");

            entity.HasOne(d => d.EstadoRecurso).WithMany(p => p.Recursos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recurso_Estado");

            entity.HasOne(d => d.TipoRecurso).WithMany(p => p.Recursos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recurso_Tipo");

            entity.HasMany(d => d.CategoriaRecursos).WithMany(p => p.Recursos)
                .UsingEntity<Dictionary<string, object>>(
                    "RecursoCategorium",
                    r => r.HasOne<CategoriaRecurso>().WithMany()
                        .HasForeignKey("CategoriaRecursoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RecursoCategoria_Categoria"),
                    l => l.HasOne<Recurso>().WithMany()
                        .HasForeignKey("RecursoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RecursoCategoria_Recurso"),
                    j =>
                    {
                        j.HasKey("RecursoId", "CategoriaRecursoId");
                        j.ToTable("RecursoCategoria");
                        j.HasIndex(new[] { "CategoriaRecursoId", "RecursoId" }, "IX_RecursoCategoria_Categoria");
                    });
        });

        modelBuilder.Entity<RegistroProgresoFisico>(entity =>
        {
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Cliente).WithMany(p => p.RegistroProgresoFisicos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistroProgresoFisico_Cliente");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.RequiereCita).HasDefaultValue(true);
        });

        modelBuilder.Entity<SesionActividad>(entity =>
        {
            entity.HasIndex(e => new { e.EspacioId, e.FechaHoraInicio }, "IX_SesionActividad_Espacio_Fecha").HasFilter("([EspacioId] IS NOT NULL)");

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Actividad).WithMany(p => p.SesionActividads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionActividad_Actividad");

            entity.HasOne(d => d.Espacio).WithMany(p => p.SesionActividads).HasConstraintName("FK_SesionActividad_Espacio");

            entity.HasOne(d => d.EstadoSesionActividad).WithMany(p => p.SesionActividads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionActividad_Estado");
        });

        modelBuilder.Entity<SesionActividadColaborador>(entity =>
        {
            entity.HasOne(d => d.Colaborador).WithMany(p => p.SesionActividadColaboradors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionActividadColaborador_Colaborador");

            entity.HasOne(d => d.SesionActividad).WithMany(p => p.SesionActividadColaboradors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionActividadColaborador_Sesion");
        });

        modelBuilder.Entity<TiempoComidum>(entity =>
        {
            entity.Property(e => e.TiempoComidaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoAccionAuditorium>(entity =>
        {
            entity.Property(e => e.TipoAccionAuditoriaId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoAntecedenteSalud>(entity =>
        {
            entity.Property(e => e.TipoAntecedenteSaludId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoDescuento>(entity =>
        {
            entity.Property(e => e.TipoDescuentoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoIdentificacion>(entity =>
        {
            entity.Property(e => e.TipoIdentificacionId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoMedicionFisica>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoMovimientoInventario>(entity =>
        {
            entity.Property(e => e.TipoMovimientoInventarioId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoNotificacion>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<TipoRecurso>(entity =>
        {
            entity.Property(e => e.TipoRecursoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<UnidadMedidum>(entity =>
        {
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<VwAuditoriaDetalle>(entity =>
        {
            entity.ToView("vw_AuditoriaDetalle");
        });

        modelBuilder.Entity<VwBibliotecaPublicadum>(entity =>
        {
            entity.ToView("vw_BibliotecaPublicada");
        });

        modelBuilder.Entity<VwConsultaSeguimiento>(entity =>
        {
            entity.ToView("vw_ConsultaSeguimiento");
        });

        modelBuilder.Entity<VwEvaluacionesCita>(entity =>
        {
            entity.ToView("vw_EvaluacionesCitas");
        });

        modelBuilder.Entity<VwEvolucionFisica>(entity =>
        {
            entity.ToView("vw_EvolucionFisica");
        });

        modelBuilder.Entity<VwExistenciaProducto>(entity =>
        {
            entity.ToView("vw_ExistenciaProducto");
        });

        modelBuilder.Entity<VwFacturaSaldo>(entity =>
        {
            entity.ToView("vw_FacturaSaldo");
        });

        modelBuilder.Entity<VwNotificacionesUsuario>(entity =>
        {
            entity.ToView("vw_NotificacionesUsuario");
        });

        modelBuilder.Entity<VwPlanNutricionalDetalle>(entity =>
        {
            entity.ToView("vw_PlanNutricionalDetalle");
        });

        modelBuilder.Entity<VwPromocionesPlane>(entity =>
        {
            entity.ToView("vw_PromocionesPlanes");
        });

        modelBuilder.Entity<VwSesionActividadCupo>(entity =>
        {
            entity.ToView("vw_SesionActividadCupos");
        });

        modelBuilder.Entity<VwValoracionColaborador>(entity =>
        {
            entity.ToView("vw_ValoracionColaborador");
        });
        modelBuilder.HasSequence("SeqNumeroFactura");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
