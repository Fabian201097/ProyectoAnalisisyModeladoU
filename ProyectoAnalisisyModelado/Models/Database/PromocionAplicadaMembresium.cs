using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("MembresiaClienteId", Name = "IX_PromocionAplicada_Membresia")]
[Index("MembresiaClienteId", "PromocionId", Name = "UQ_PromocionAplicada_MembresiaPromocion", IsUnique = true)]
public partial class PromocionAplicadaMembresium
{
    [Key]
    public long PromocionAplicadaMembresiaId { get; set; }

    public long MembresiaClienteId { get; set; }

    public int PromocionId { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal MontoDescuentoAplicado { get; set; }

    [Precision(0)]
    public DateTime FechaAplicacion { get; set; }

    [ForeignKey("MembresiaClienteId")]
    [InverseProperty("PromocionAplicadaMembresia")]
    public virtual MembresiaCliente MembresiaCliente { get; set; } = null!;

    [ForeignKey("PromocionId")]
    [InverseProperty("PromocionAplicadaMembresia")]
    public virtual Promocion Promocion { get; set; } = null!;
}
