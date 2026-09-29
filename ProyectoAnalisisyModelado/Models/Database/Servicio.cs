using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Servicio")]
[Index("Nombre", Name = "UQ_Servicio_Nombre", IsUnique = true)]
public partial class Servicio
{
    [Key]
    public int ServicioId { get; set; }

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public short DuracionMinutos { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Precio { get; set; }

    public bool RequiereCita { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [InverseProperty("Servicio")]
    public virtual ICollection<ColaboradorServicio> ColaboradorServicios { get; set; } = new List<ColaboradorServicio>();

    [InverseProperty("Servicio")]
    public virtual ICollection<DetalleFacturaServicio> DetalleFacturaServicios { get; set; } = new List<DetalleFacturaServicio>();

    [InverseProperty("Servicio")]
    public virtual ICollection<PlanMembresiaServicio> PlanMembresiaServicios { get; set; } = new List<PlanMembresiaServicio>();
}
