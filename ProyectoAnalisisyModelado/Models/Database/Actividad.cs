using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Actividad")]
[Index("Nombre", Name = "UQ_Actividad_Nombre", IsUnique = true)]
public partial class Actividad
{
    [Key]
    public int ActividadId { get; set; }

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public short? DuracionMinutos { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [InverseProperty("Actividad")]
    public virtual ICollection<SesionActividad> SesionActividads { get; set; } = new List<SesionActividad>();
}
