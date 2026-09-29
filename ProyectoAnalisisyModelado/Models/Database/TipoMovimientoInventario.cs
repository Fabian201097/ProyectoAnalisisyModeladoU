using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoMovimientoInventario")]
[Index("Codigo", Name = "UQ_TipoMovimientoInventario_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoMovimientoInventario_Nombre", IsUnique = true)]
public partial class TipoMovimientoInventario
{
    [Key]
    public byte TipoMovimientoInventarioId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    public short Factor { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("TipoMovimientoInventario")]
    public virtual ICollection<MovimientoInventario> MovimientoInventarios { get; set; } = new List<MovimientoInventario>();
}
