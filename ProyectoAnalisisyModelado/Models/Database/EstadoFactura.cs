using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoFactura")]
[Index("Codigo", Name = "UQ_EstadoFactura_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoFactura_Nombre", IsUnique = true)]
public partial class EstadoFactura
{
    [Key]
    public byte EstadoFacturaId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("EstadoFactura")]
    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
