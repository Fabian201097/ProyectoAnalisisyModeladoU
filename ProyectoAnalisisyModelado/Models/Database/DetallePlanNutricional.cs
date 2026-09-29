using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("DetallePlanNutricional")]
[Index("PlanNutricionalComidaId", "OrdenVisual", Name = "IX_DetallePlanNutricional_Comida")]
public partial class DetallePlanNutricional
{
    [Key]
    public long DetallePlanNutricionalId { get; set; }

    public long PlanNutricionalComidaId { get; set; }

    [StringLength(500)]
    public string Descripcion { get; set; } = null!;

    [Column(TypeName = "decimal(10, 3)")]
    public decimal? Cantidad { get; set; }

    [StringLength(50)]
    public string? Unidad { get; set; }

    public short OrdenVisual { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("PlanNutricionalComidaId")]
    [InverseProperty("DetallePlanNutricionals")]
    public virtual PlanNutricionalComidum PlanNutricionalComida { get; set; } = null!;
}
