using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwSesionActividadCupo
{
    public long SesionActividadId { get; set; }

    public int ActividadId { get; set; }

    [StringLength(120)]
    public string Actividad { get; set; } = null!;

    [Precision(0)]
    public DateTime FechaHoraInicio { get; set; }

    [Precision(0)]
    public DateTime FechaHoraFin { get; set; }

    public short CupoMaximo { get; set; }

    public int? CuposOcupados { get; set; }

    public int? CuposDisponibles { get; set; }

    public int? PersonasEnEspera { get; set; }
}
