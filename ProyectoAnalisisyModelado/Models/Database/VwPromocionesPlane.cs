using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwPromocionesPlane
{
    public int PromocionId { get; set; }

    public int PlanMembresiaId { get; set; }

    [StringLength(100)]
    public string PlanMembresia { get; set; } = null!;

    [StringLength(40)]
    public string? CodigoPromocion { get; set; }

    [StringLength(120)]
    public string Promocion { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string TipoDescuentoCodigo { get; set; } = null!;

    [StringLength(60)]
    public string TipoDescuento { get; set; } = null!;

    [Column(TypeName = "decimal(12, 2)")]
    public decimal ValorDescuento { get; set; }

    [Precision(0)]
    public DateTime FechaInicio { get; set; }

    [Precision(0)]
    public DateTime FechaFin { get; set; }

    public bool Activo { get; set; }
}
