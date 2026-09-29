using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_UnidadMedida_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_UnidadMedida_Nombre", IsUnique = true)]
public partial class UnidadMedidum
{
    [Key]
    public short UnidadMedidaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool PermiteDecimales { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("UnidadMedida")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
