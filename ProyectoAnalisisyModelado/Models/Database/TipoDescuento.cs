using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoDescuento")]
[Index("Codigo", Name = "UQ_TipoDescuento_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoDescuento_Nombre", IsUnique = true)]
public partial class TipoDescuento
{
    [Key]
    public byte TipoDescuentoId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoDescuento")]
    public virtual ICollection<Promocion> Promocions { get; set; } = new List<Promocion>();
}
