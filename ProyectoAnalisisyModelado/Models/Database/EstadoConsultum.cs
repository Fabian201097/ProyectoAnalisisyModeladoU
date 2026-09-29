using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_EstadoConsulta_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoConsulta_Nombre", IsUnique = true)]
public partial class EstadoConsultum
{
    [Key]
    public byte EstadoConsultaId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoConsulta")]
    public virtual ICollection<Consultum> Consulta { get; set; } = new List<Consultum>();

    [InverseProperty("EstadoConsulta")]
    public virtual ICollection<HistorialEstadoConsultum> HistorialEstadoConsulta { get; set; } = new List<HistorialEstadoConsultum>();
}
