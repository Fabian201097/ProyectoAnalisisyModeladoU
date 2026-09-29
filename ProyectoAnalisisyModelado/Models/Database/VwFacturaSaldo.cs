using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwFacturaSaldo
{
    public long FacturaId { get; set; }

    public long NumeroFactura { get; set; }

    public int ClienteId { get; set; }

    [Precision(0)]
    public DateTime FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public byte EstadoFacturaId { get; set; }

    [Column(TypeName = "decimal(38, 4)")]
    public decimal TotalFactura { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal TotalPagado { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal? SaldoPendiente { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string EstadoPagoFactura { get; set; } = null!;
}
