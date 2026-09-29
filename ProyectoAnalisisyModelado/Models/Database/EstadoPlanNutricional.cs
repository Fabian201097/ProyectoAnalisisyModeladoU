using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoPlanNutricional")]
[Index("Codigo", Name = "UQ_EstadoPlanNutricional_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoPlanNutricional_Nombre", IsUnique = true)]
public partial class EstadoPlanNutricional
{
    [Key]
    public byte EstadoPlanNutricionalId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoPlanNutricional")]
    public virtual ICollection<HistorialEstadoPlanNutricional> HistorialEstadoPlanNutricionals { get; set; } = new List<HistorialEstadoPlanNutricional>();

    [InverseProperty("EstadoPlanNutricional")]
    public virtual ICollection<PlanNutricional> PlanNutricionals { get; set; } = new List<PlanNutricional>();
}
