using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Nombre", Name = "UQ_PlanMembresia_Nombre", IsUnique = true)]
public partial class PlanMembresium
{
    [Key]
    public int PlanMembresiaId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public short DuracionDias { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [InverseProperty("PlanMembresia")]
    public virtual ICollection<MembresiaCliente> MembresiaClientes { get; set; } = new List<MembresiaCliente>();

    [InverseProperty("PlanMembresia")]
    public virtual ICollection<PlanMembresiaServicio> PlanMembresiaServicios { get; set; } = new List<PlanMembresiaServicio>();

    [ForeignKey("PlanMembresiaId")]
    [InverseProperty("PlanMembresia")]
    public virtual ICollection<Promocion> Promocions { get; set; } = new List<Promocion>();
}
