using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Pago")]
[Index("ClienteId", "FechaPago", Name = "IX_Pago_Cliente_Fecha")]
public partial class Pago
{
    [Key]
    public long PagoId { get; set; }

    public int ClienteId { get; set; }

    public byte MetodoPagoId { get; set; }

    public byte EstadoPagoId { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal Monto { get; set; }

    [Precision(0)]
    public DateTime FechaPago { get; set; }

    [StringLength(100)]
    public string? Referencia { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Pagos")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("EstadoPagoId")]
    [InverseProperty("Pagos")]
    public virtual EstadoPago EstadoPago { get; set; } = null!;

    [ForeignKey("MetodoPagoId")]
    [InverseProperty("Pagos")]
    public virtual MetodoPago MetodoPago { get; set; } = null!;

    [InverseProperty("Pago")]
    public virtual ICollection<PagoFactura> PagoFacturas { get; set; } = new List<PagoFactura>();
}
