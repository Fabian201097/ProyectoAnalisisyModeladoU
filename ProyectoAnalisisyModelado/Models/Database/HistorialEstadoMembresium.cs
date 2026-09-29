using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("MembresiaClienteId", "FechaCambio", Name = "IX_HistorialEstadoMembresia_Membresia")]
public partial class HistorialEstadoMembresium
{
    [Key]
    public long HistorialEstadoMembresiaId { get; set; }

    public long MembresiaClienteId { get; set; }

    public byte EstadoMembresiaId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("EstadoMembresiaId")]
    [InverseProperty("HistorialEstadoMembresia")]
    public virtual EstadoMembresium EstadoMembresia { get; set; } = null!;

    [ForeignKey("MembresiaClienteId")]
    [InverseProperty("HistorialEstadoMembresia")]
    public virtual MembresiaCliente MembresiaCliente { get; set; } = null!;
}
