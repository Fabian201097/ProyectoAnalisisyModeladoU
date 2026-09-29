using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("AsistenciaActividad")]
public partial class AsistenciaActividad
{
    [Key]
    public long InscripcionActividadId { get; set; }

    public bool Asistio { get; set; }

    [Precision(0)]
    public DateTime FechaRegistro { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(300)]
    public string? Observacion { get; set; }

    [ForeignKey("InscripcionActividadId")]
    [InverseProperty("AsistenciaActividad")]
    public virtual InscripcionActividad InscripcionActividad { get; set; } = null!;
}
