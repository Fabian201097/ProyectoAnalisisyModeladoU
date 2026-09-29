using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoRecurso")]
[Index("Codigo", Name = "UQ_TipoRecurso_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoRecurso_Nombre", IsUnique = true)]
public partial class TipoRecurso
{
    [Key]
    public byte TipoRecursoId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoRecurso")]
    public virtual ICollection<Recurso> Recursos { get; set; } = new List<Recurso>();
}
