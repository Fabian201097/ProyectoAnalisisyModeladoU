using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("InscripcionActividad")]
[Index("ClienteId", "FechaInscripcion", Name = "IX_InscripcionActividad_Cliente_Fecha")]
[Index("SesionActividadId", "EstadoInscripcionActividadId", Name = "IX_InscripcionActividad_Sesion_Estado")]
[Index("SesionActividadId", "ClienteId", Name = "UQ_InscripcionActividad_SesionCliente", IsUnique = true)]
public partial class InscripcionActividad
{
    [Key]
    public long InscripcionActividadId { get; set; }

    public long SesionActividadId { get; set; }

    public int ClienteId { get; set; }

    public byte EstadoInscripcionActividadId { get; set; }

    [Precision(0)]
    public DateTime FechaInscripcion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [InverseProperty("InscripcionActividad")]
    public virtual AsistenciaActividad? AsistenciaActividad { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("InscripcionActividads")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("EstadoInscripcionActividadId")]
    [InverseProperty("InscripcionActividads")]
    public virtual EstadoInscripcionActividad EstadoInscripcionActividad { get; set; } = null!;

    [InverseProperty("InscripcionActividad")]
    public virtual EvaluacionActividad? EvaluacionActividad { get; set; }

    [InverseProperty("InscripcionActividad")]
    public virtual ICollection<HistorialEstadoInscripcion> HistorialEstadoInscripcions { get; set; } = new List<HistorialEstadoInscripcion>();

    [ForeignKey("SesionActividadId")]
    [InverseProperty("InscripcionActividads")]
    public virtual SesionActividad SesionActividad { get; set; } = null!;
}
