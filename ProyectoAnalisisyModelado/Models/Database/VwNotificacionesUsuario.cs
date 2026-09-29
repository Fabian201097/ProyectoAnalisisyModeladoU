using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwNotificacionesUsuario
{
    public long NotificacionId { get; set; }

    public int PersonaId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string TipoCodigo { get; set; } = null!;

    [StringLength(100)]
    public string TipoNotificacion { get; set; } = null!;

    [StringLength(150)]
    public string Titulo { get; set; } = null!;

    [StringLength(1000)]
    public string Mensaje { get; set; } = null!;

    [Precision(0)]
    public DateTime? FechaProgramada { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaLeida { get; set; }

    public int Leida { get; set; }
}
