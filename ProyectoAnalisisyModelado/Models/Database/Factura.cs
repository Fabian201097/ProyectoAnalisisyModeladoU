using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Factura")]
[Index("ClienteId", "FechaEmision", Name = "IX_Factura_Cliente_Fecha")]
[Index("NumeroFactura", Name = "UQ_Factura_NumeroFactura", IsUnique = true)]
public partial class Factura
{
    [Key]
    public long FacturaId { get; set; }

    public long NumeroFactura { get; set; }

    public int ClienteId { get; set; }

    public byte EstadoFacturaId { get; set; }

    [Precision(0)]
    public DateTime FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Facturas")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("Factura")]
    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    [ForeignKey("EstadoFacturaId")]
    [InverseProperty("Facturas")]
    public virtual EstadoFactura EstadoFactura { get; set; } = null!;

    [InverseProperty("Factura")]
    public virtual ICollection<PagoFactura> PagoFacturas { get; set; } = new List<PagoFactura>();
}
