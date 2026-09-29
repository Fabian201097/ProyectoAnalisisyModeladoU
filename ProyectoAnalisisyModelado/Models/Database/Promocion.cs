using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Promocion")]
[Index("FechaInicio", "FechaFin", "Activo", Name = "IX_Promocion_Vigencia")]
[Index("Nombre", Name = "UQ_Promocion_Nombre", IsUnique = true)]
public partial class Promocion
{
    [Key]
    public int PromocionId { get; set; }

    public byte TipoDescuentoId { get; set; }

    [StringLength(40)]
    public string? Codigo { get; set; }

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal ValorDescuento { get; set; }

    [Precision(0)]
    public DateTime FechaInicio { get; set; }

    [Precision(0)]
    public DateTime FechaFin { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [InverseProperty("Promocion")]
    public virtual ICollection<PromocionAplicadaMembresium> PromocionAplicadaMembresia { get; set; } = new List<PromocionAplicadaMembresium>();

    [ForeignKey("TipoDescuentoId")]
    [InverseProperty("Promocions")]
    public virtual TipoDescuento TipoDescuento { get; set; } = null!;

    [ForeignKey("PromocionId")]
    [InverseProperty("Promocions")]
    public virtual ICollection<PlanMembresium> PlanMembresia { get; set; } = new List<PlanMembresium>();
}
