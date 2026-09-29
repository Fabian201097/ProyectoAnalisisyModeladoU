using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("MetodoPago")]
[Index("Codigo", Name = "UQ_MetodoPago_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_MetodoPago_Nombre", IsUnique = true)]
public partial class MetodoPago
{
    [Key]
    public byte MetodoPagoId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("MetodoPago")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
