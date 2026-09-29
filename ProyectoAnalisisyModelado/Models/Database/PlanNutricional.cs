using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("PlanNutricional")]
[Index("ClienteId", "EstadoPlanNutricionalId", Name = "IX_PlanNutricional_Cliente_Estado")]
[Index("NutricionistaId", "FechaInicio", Name = "IX_PlanNutricional_Nutricionista")]
public partial class PlanNutricional
{
    [Key]
    public long PlanNutricionalId { get; set; }

    public int ClienteId { get; set; }

    public int NutricionistaId { get; set; }

    public byte EstadoPlanNutricionalId { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Objetivo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    [StringLength(2000)]
    public string? IndicacionesGenerales { get; set; }

    public long? PlanAnteriorId { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("PlanNutricionals")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("EstadoPlanNutricionalId")]
    [InverseProperty("PlanNutricionals")]
    public virtual EstadoPlanNutricional EstadoPlanNutricional { get; set; } = null!;

    [InverseProperty("PlanNutricional")]
    public virtual ICollection<HistorialEstadoPlanNutricional> HistorialEstadoPlanNutricionals { get; set; } = new List<HistorialEstadoPlanNutricional>();

    [InverseProperty("PlanAnterior")]
    public virtual ICollection<PlanNutricional> InversePlanAnterior { get; set; } = new List<PlanNutricional>();

    [ForeignKey("NutricionistaId")]
    [InverseProperty("PlanNutricionals")]
    public virtual Colaborador Nutricionista { get; set; } = null!;

    [ForeignKey("PlanAnteriorId")]
    [InverseProperty("InversePlanAnterior")]
    public virtual PlanNutricional? PlanAnterior { get; set; }

    [InverseProperty("PlanNutricional")]
    public virtual ICollection<PlanNutricionalComidum> PlanNutricionalComida { get; set; } = new List<PlanNutricionalComidum>();
}
