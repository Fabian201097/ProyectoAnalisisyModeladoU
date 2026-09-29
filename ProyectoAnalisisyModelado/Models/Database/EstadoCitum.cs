using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_EstadoCita_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoCita_Nombre", IsUnique = true)]
public partial class EstadoCitum
{
    [Key]
    public byte EstadoCitaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoCita")]
    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    [InverseProperty("EstadoCita")]
    public virtual ICollection<HistorialEstadoCitum> HistorialEstadoCita { get; set; } = new List<HistorialEstadoCitum>();
}
