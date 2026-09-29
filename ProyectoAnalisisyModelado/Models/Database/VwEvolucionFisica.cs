using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwEvolucionFisica
{
    public long RegistroProgresoFisicoId { get; set; }

    public int ClienteId { get; set; }

    [Precision(0)]
    public DateTime FechaRegistro { get; set; }

    public short TipoMedicionFisicaId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string CodigoMedicion { get; set; } = null!;

    [StringLength(100)]
    public string Medicion { get; set; } = null!;

    [StringLength(20)]
    public string UnidadMedida { get; set; } = null!;

    [Column(TypeName = "decimal(10, 3)")]
    public decimal Valor { get; set; }
}
