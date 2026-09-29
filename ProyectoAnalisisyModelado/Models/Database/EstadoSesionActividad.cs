using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoSesionActividad")]
[Index("Codigo", Name = "UQ_EstadoSesionActividad_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoSesionActividad_Nombre", IsUnique = true)]
public partial class EstadoSesionActividad
{
    [Key]
    public byte EstadoSesionActividadId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoSesionActividad")]
    public virtual ICollection<SesionActividad> SesionActividads { get; set; } = new List<SesionActividad>();
}
