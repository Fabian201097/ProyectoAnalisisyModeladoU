using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoMetaFisica")]
[Index("Codigo", Name = "UQ_EstadoMetaFisica_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoMetaFisica_Nombre", IsUnique = true)]
public partial class EstadoMetaFisica
{
    [Key]
    public byte EstadoMetaFisicaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoMetaFisica")]
    public virtual ICollection<MetaFisica> MetaFisicas { get; set; } = new List<MetaFisica>();
}
