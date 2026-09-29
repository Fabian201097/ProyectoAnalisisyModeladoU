using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("SesionActividad")]
[Index("ActividadId", "FechaHoraInicio", Name = "IX_SesionActividad_Actividad_Fecha")]
[Index("FechaHoraInicio", "EstadoSesionActividadId", Name = "IX_SesionActividad_Fecha")]
public partial class SesionActividad
{
    [Key]
    public long SesionActividadId { get; set; }

    public int ActividadId { get; set; }

    public byte EstadoSesionActividadId { get; set; }

    public short? EspacioId { get; set; }

    [Precision(0)]
    public DateTime FechaHoraInicio { get; set; }

    [Precision(0)]
    public DateTime FechaHoraFin { get; set; }

    public short CupoMaximo { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("ActividadId")]
    [InverseProperty("SesionActividads")]
    public virtual Actividad Actividad { get; set; } = null!;

    [ForeignKey("EspacioId")]
    [InverseProperty("SesionActividads")]
    public virtual Espacio? Espacio { get; set; }

    [ForeignKey("EstadoSesionActividadId")]
    [InverseProperty("SesionActividads")]
    public virtual EstadoSesionActividad EstadoSesionActividad { get; set; } = null!;

    [InverseProperty("SesionActividad")]
    public virtual ICollection<InscripcionActividad> InscripcionActividads { get; set; } = new List<InscripcionActividad>();

    [InverseProperty("SesionActividad")]
    public virtual ICollection<SesionActividadColaborador> SesionActividadColaboradors { get; set; } = new List<SesionActividadColaborador>();
}
