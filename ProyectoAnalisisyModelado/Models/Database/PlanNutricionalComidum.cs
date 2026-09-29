using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("PlanNutricionalId", "DiaSemana", "TiempoComidaId", Name = "IX_PlanNutricionalComida_Plan_Dia")]
public partial class PlanNutricionalComidum
{
    [Key]
    public long PlanNutricionalComidaId { get; set; }

    public long PlanNutricionalId { get; set; }

    public byte TiempoComidaId { get; set; }

    public byte? DiaSemana { get; set; }

    [Precision(0)]
    public TimeOnly? HoraSugerida { get; set; }

    [StringLength(1000)]
    public string? Indicaciones { get; set; }

    [InverseProperty("PlanNutricionalComida")]
    public virtual ICollection<DetallePlanNutricional> DetallePlanNutricionals { get; set; } = new List<DetallePlanNutricional>();

    [ForeignKey("PlanNutricionalId")]
    [InverseProperty("PlanNutricionalComida")]
    public virtual PlanNutricional PlanNutricional { get; set; } = null!;

    [ForeignKey("TiempoComidaId")]
    [InverseProperty("PlanNutricionalComida")]
    public virtual TiempoComidum TiempoComida { get; set; } = null!;
}
