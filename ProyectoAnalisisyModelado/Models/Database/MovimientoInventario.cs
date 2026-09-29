using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("MovimientoInventario")]
[Index("ProductoId", "FechaMovimiento", Name = "IX_MovimientoInventario_Producto_Fecha")]
public partial class MovimientoInventario
{
    [Key]
    public long MovimientoInventarioId { get; set; }

    public int ProductoId { get; set; }

    public byte TipoMovimientoInventarioId { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal Cantidad { get; set; }

    [Precision(0)]
    public DateTime FechaMovimiento { get; set; }

    [StringLength(100)]
    public string? Referencia { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [ForeignKey("ProductoId")]
    [InverseProperty("MovimientoInventarios")]
    public virtual Producto Producto { get; set; } = null!;

    [ForeignKey("TipoMovimientoInventarioId")]
    [InverseProperty("MovimientoInventarios")]
    public virtual TipoMovimientoInventario TipoMovimientoInventario { get; set; } = null!;
}
