using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("CategoriaProducto")]
[Index("Nombre", Name = "UQ_CategoriaProducto_Nombre", IsUnique = true)]
public partial class CategoriaProducto
{
    [Key]
    public int CategoriaProductoId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("CategoriaProducto")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
