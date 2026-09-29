using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("DetalleFactura")]
[Index("FacturaId", Name = "IX_DetalleFactura_Factura")]
public partial class DetalleFactura
{
    [Key]
    public long DetalleFacturaId { get; set; }

    public long FacturaId { get; set; }

    [StringLength(250)]
    public string Descripcion { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Cantidad { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal DescuentoMonto { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal ImpuestoMonto { get; set; }

    [Column(TypeName = "decimal(25, 4)")]
    public decimal? TotalLinea { get; set; }

    [InverseProperty("DetalleFactura")]
    public virtual DetalleFacturaMembresium? DetalleFacturaMembresium { get; set; }

    [InverseProperty("DetalleFactura")]
    public virtual DetalleFacturaProducto? DetalleFacturaProducto { get; set; }

    [InverseProperty("DetalleFactura")]
    public virtual DetalleFacturaServicio? DetalleFacturaServicio { get; set; }

    [ForeignKey("FacturaId")]
    [InverseProperty("DetalleFacturas")]
    public virtual Factura Factura { get; set; } = null!;
}
