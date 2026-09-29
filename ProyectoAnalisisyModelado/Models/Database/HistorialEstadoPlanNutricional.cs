using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("HistorialEstadoPlanNutricional")]
[Index("PlanNutricionalId", "FechaCambio", Name = "IX_HistorialEstadoPlanNutricional_Plan")]
public partial class HistorialEstadoPlanNutricional
{
    [Key]
    public long HistorialEstadoPlanNutricionalId { get; set; }

    public long PlanNutricionalId { get; set; }

    public byte EstadoPlanNutricionalId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("EstadoPlanNutricionalId")]
    [InverseProperty("HistorialEstadoPlanNutricionals")]
    public virtual EstadoPlanNutricional EstadoPlanNutricional { get; set; } = null!;

    [ForeignKey("PlanNutricionalId")]
    [InverseProperty("HistorialEstadoPlanNutricionals")]
    public virtual PlanNutricional PlanNutricional { get; set; } = null!;
}
