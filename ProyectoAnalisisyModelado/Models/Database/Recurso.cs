using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Recurso")]
[Index("AutorColaboradorId", "FechaCreacion", Name = "IX_Recurso_Autor_Fecha", IsDescending = new[] { false, true })]
[Index("EstadoRecursoId", "FechaCreacion", Name = "IX_Recurso_Estado_Fecha", IsDescending = new[] { false, true })]
public partial class Recurso
{
    [Key]
    public long RecursoId { get; set; }

    public int AutorColaboradorId { get; set; }

    public byte TipoRecursoId { get; set; }

    public byte EstadoRecursoId { get; set; }

    [StringLength(200)]
    public string Titulo { get; set; } = null!;

    [StringLength(500)]
    public string? Resumen { get; set; }

    public string? Contenido { get; set; }

    [StringLength(1000)]
    public string? UrlRecurso { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [Precision(0)]
    public DateTime? FechaPublicacion { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("AutorColaboradorId")]
    [InverseProperty("Recursos")]
    public virtual Colaborador AutorColaborador { get; set; } = null!;

    [ForeignKey("EstadoRecursoId")]
    [InverseProperty("Recursos")]
    public virtual EstadoRecurso EstadoRecurso { get; set; } = null!;

    [InverseProperty("Recurso")]
    public virtual ICollection<HistorialEstadoRecurso> HistorialEstadoRecursos { get; set; } = new List<HistorialEstadoRecurso>();

    [ForeignKey("TipoRecursoId")]
    [InverseProperty("Recursos")]
    public virtual TipoRecurso TipoRecurso { get; set; } = null!;

    [ForeignKey("RecursoId")]
    [InverseProperty("Recursos")]
    public virtual ICollection<CategoriaRecurso> CategoriaRecursos { get; set; } = new List<CategoriaRecurso>();
}
