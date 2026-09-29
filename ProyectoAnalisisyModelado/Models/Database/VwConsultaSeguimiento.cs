using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwConsultaSeguimiento
{
    public long ConsultaId { get; set; }

    public int ClienteId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string EstadoCodigo { get; set; } = null!;

    [StringLength(60)]
    public string Estado { get; set; } = null!;

    [StringLength(150)]
    public string Asunto { get; set; } = null!;

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaCierre { get; set; }

    public int? ColaboradorAsignadoId { get; set; }

    [Precision(0)]
    public DateTime UltimaActividad { get; set; }

    [Precision(0)]
    public DateTime? PrimeraRespuestaColaborador { get; set; }

    public int? MinutosPrimeraRespuesta { get; set; }
}
