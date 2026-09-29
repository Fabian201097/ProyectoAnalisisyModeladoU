using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Producto")]
[Index("CategoriaProductoId", "Activo", Name = "IX_Producto_Categoria")]
[Index("Codigo", Name = "UQ_Producto_Codigo", IsUnique = true)]
public partial class Producto
{
    [Key]
    public int ProductoId { get; set; }

    public int CategoriaProductoId { get; set; }

    public short UnidadMedidaId { get; set; }

    [StringLength(50)]
    public string Codigo { get; set; } = null!;

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? StockMinimo { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? PrecioVenta { get; set; }

    public bool EsVendible { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("CategoriaProductoId")]
    [InverseProperty("Productos")]
    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    [InverseProperty("Producto")]
    public virtual ICollection<DetalleFacturaProducto> DetalleFacturaProductos { get; set; } = new List<DetalleFacturaProducto>();

    [InverseProperty("Producto")]
    public virtual ICollection<MovimientoInventario> MovimientoInventarios { get; set; } = new List<MovimientoInventario>();

    [ForeignKey("UnidadMedidaId")]
    [InverseProperty("Productos")]
    public virtual UnidadMedidum UnidadMedida { get; set; } = null!;
}
