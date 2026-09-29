using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwValoracionColaborador
{
    public int ColaboradorId { get; set; }

    public int? CantidadEvaluaciones { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? PromedioCalificacion { get; set; }
}
