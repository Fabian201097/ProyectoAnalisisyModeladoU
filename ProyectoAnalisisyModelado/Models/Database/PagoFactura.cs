using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("PagoId", "FacturaId")]
[Table("PagoFactura")]
[Index("FacturaId", Name = "IX_PagoFactura_Factura")]
public partial class PagoFactura
{
    [Key]
    public long PagoId { get; set; }

    [Key]
    public long FacturaId { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal MontoAplicado { get; set; }

    [Precision(0)]
    public DateTime FechaAplicacion { get; set; }

    [ForeignKey("FacturaId")]
    [InverseProperty("PagoFacturas")]
    public virtual Factura Factura { get; set; } = null!;

    [ForeignKey("PagoId")]
    [InverseProperty("PagoFacturas")]
    public virtual Pago Pago { get; set; } = null!;
}
