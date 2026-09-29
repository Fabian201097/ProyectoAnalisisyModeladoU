using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwAuditoriaDetalle
{
    public long AuditoriaId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string AccionCodigo { get; set; } = null!;

    [StringLength(80)]
    public string Accion { get; set; } = null!;

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(100)]
    public string Entidad { get; set; } = null!;

    [StringLength(100)]
    public string? RegistroId { get; set; }

    public string? DatosAnteriores { get; set; }

    public string? DatosNuevos { get; set; }

    [Column("DireccionIP")]
    [StringLength(45)]
    [Unicode(false)]
    public string? DireccionIp { get; set; }

    [StringLength(1000)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaEvento { get; set; }
}
