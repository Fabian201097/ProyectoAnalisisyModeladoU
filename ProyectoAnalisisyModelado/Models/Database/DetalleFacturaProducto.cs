using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("DetalleFacturaProducto")]
[Index("ProductoId", Name = "IX_DetalleFacturaProducto_Producto")]
public partial class DetalleFacturaProducto
{
    [Key]
    public long DetalleFacturaId { get; set; }

    public int ProductoId { get; set; }

    [ForeignKey("DetalleFacturaId")]
    [InverseProperty("DetalleFacturaProducto")]
    public virtual DetalleFactura DetalleFactura { get; set; } = null!;

    [ForeignKey("ProductoId")]
    [InverseProperty("DetalleFacturaProductos")]
    public virtual Producto Producto { get; set; } = null!;
}
