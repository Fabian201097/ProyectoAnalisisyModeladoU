using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_EstadoMembresia_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoMembresia_Nombre", IsUnique = true)]
public partial class EstadoMembresium
{
    [Key]
    public byte EstadoMembresiaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoMembresia")]
    public virtual ICollection<HistorialEstadoMembresium> HistorialEstadoMembresia { get; set; } = new List<HistorialEstadoMembresium>();

    [InverseProperty("EstadoMembresia")]
    public virtual ICollection<MembresiaCliente> MembresiaClientes { get; set; } = new List<MembresiaCliente>();
}
