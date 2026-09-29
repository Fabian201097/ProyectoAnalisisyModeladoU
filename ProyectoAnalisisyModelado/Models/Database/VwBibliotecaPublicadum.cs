using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Keyless]
public partial class VwBibliotecaPublicadum
{
    public long RecursoId { get; set; }

    [StringLength(200)]
    public string Titulo { get; set; } = null!;

    [StringLength(500)]
    public string? Resumen { get; set; }

    public string? Contenido { get; set; }

    [StringLength(1000)]
    public string? UrlRecurso { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string TipoCodigo { get; set; } = null!;

    [StringLength(60)]
    public string TipoRecurso { get; set; } = null!;

    public int AutorColaboradorId { get; set; }

    [Precision(0)]
    public DateTime? FechaPublicacion { get; set; }
}
