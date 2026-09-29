using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwEvaluacionesCita
{
    public long EvaluacionCitaId { get; set; }

    public long CitaId { get; set; }

    public int ClienteId { get; set; }

    public int ColaboradorId { get; set; }

    public int ServicioId { get; set; }

    [StringLength(120)]
    public string Servicio { get; set; } = null!;

    public byte Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }

    [Precision(0)]
    public DateTime FechaEvaluacion { get; set; }
}
