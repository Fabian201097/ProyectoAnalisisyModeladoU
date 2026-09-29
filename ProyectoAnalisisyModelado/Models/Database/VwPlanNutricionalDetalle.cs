using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwPlanNutricionalDetalle
{
    public long PlanNutricionalId { get; set; }

    public int ClienteId { get; set; }

    public int NutricionistaId { get; set; }

    [StringLength(150)]
    public string NombrePlan { get; set; } = null!;

    public byte? DiaSemana { get; set; }

    public byte TiempoComidaId { get; set; }

    [StringLength(80)]
    public string TiempoComida { get; set; } = null!;

    public byte OrdenTiempoComida { get; set; }

    [Precision(0)]
    public TimeOnly? HoraSugerida { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(10, 3)")]
    public decimal? Cantidad { get; set; }

    [StringLength(50)]
    public string? Unidad { get; set; }

    public short? OrdenDetalle { get; set; }

    [StringLength(1000)]
    public string? Indicaciones { get; set; }
}
