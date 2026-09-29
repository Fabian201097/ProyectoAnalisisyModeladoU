using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("CategoriaRecurso")]
[Index("Nombre", Name = "UQ_CategoriaRecurso_Nombre", IsUnique = true)]
public partial class CategoriaRecurso
{
    [Key]
    public short CategoriaRecursoId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("CategoriaRecursoId")]
    [InverseProperty("CategoriaRecursos")]
    public virtual ICollection<Recurso> Recursos { get; set; } = new List<Recurso>();
}
