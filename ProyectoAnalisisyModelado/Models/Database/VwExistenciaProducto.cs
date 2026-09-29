using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwExistenciaProducto
{
    public int ProductoId { get; set; }

    [StringLength(50)]
    public string Codigo { get; set; } = null!;

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Categoria { get; set; } = null!;

    [StringLength(60)]
    public string UnidadMedida { get; set; } = null!;

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? StockMinimo { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? ExistenciaActual { get; set; }

    public int RequiereReposicion { get; set; }
}
