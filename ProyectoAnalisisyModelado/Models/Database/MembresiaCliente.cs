using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("MembresiaCliente")]
[Index("ClienteId", "EstadoMembresiaId", Name = "IX_MembresiaCliente_Cliente_Estado")]
[Index("FechaVencimiento", "EstadoMembresiaId", Name = "IX_MembresiaCliente_Vencimiento")]
public partial class MembresiaCliente
{
    [Key]
    public long MembresiaClienteId { get; set; }

    public int ClienteId { get; set; }

    public int PlanMembresiaId { get; set; }

    public byte EstadoMembresiaId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrecioAplicado { get; set; }

    public long? MembresiaAnteriorId { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("MembresiaClientes")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("MembresiaCliente")]
    public virtual ICollection<DetalleFacturaMembresium> DetalleFacturaMembresia { get; set; } = new List<DetalleFacturaMembresium>();

    [ForeignKey("EstadoMembresiaId")]
    [InverseProperty("MembresiaClientes")]
    public virtual EstadoMembresium EstadoMembresia { get; set; } = null!;

    [InverseProperty("MembresiaCliente")]
    public virtual ICollection<HistorialEstadoMembresium> HistorialEstadoMembresia { get; set; } = new List<HistorialEstadoMembresium>();

    [InverseProperty("MembresiaAnterior")]
    public virtual ICollection<MembresiaCliente> InverseMembresiaAnterior { get; set; } = new List<MembresiaCliente>();

    [ForeignKey("MembresiaAnteriorId")]
    [InverseProperty("InverseMembresiaAnterior")]
    public virtual MembresiaCliente? MembresiaAnterior { get; set; }

    [ForeignKey("PlanMembresiaId")]
    [InverseProperty("MembresiaClientes")]
    public virtual PlanMembresium PlanMembresia { get; set; } = null!;

    [InverseProperty("MembresiaCliente")]
    public virtual ICollection<PromocionAplicadaMembresium> PromocionAplicadaMembresia { get; set; } = new List<PromocionAplicadaMembresium>();
}
