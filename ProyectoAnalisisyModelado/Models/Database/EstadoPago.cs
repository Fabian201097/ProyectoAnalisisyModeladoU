using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoPago")]
[Index("Codigo", Name = "UQ_EstadoPago_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoPago_Nombre", IsUnique = true)]
public partial class EstadoPago
{
    [Key]
    public byte EstadoPagoId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoPago")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
