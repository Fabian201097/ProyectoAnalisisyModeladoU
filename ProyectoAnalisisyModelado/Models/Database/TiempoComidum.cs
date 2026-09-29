using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_TiempoComida_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TiempoComida_Nombre", IsUnique = true)]
[Index("OrdenVisual", Name = "UQ_TiempoComida_Orden", IsUnique = true)]
public partial class TiempoComidum
{
    [Key]
    public byte TiempoComidaId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    public byte OrdenVisual { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("TiempoComida")]
    public virtual ICollection<PlanNutricionalComidum> PlanNutricionalComida { get; set; } = new List<PlanNutricionalComidum>();
}
