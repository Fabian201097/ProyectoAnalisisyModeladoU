using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("DetalleFacturaServicio")]
[Index("ServicioId", Name = "IX_DetalleFacturaServicio_Servicio")]
public partial class DetalleFacturaServicio
{
    [Key]
    public long DetalleFacturaId { get; set; }

    public int ServicioId { get; set; }

    [ForeignKey("DetalleFacturaId")]
    [InverseProperty("DetalleFacturaServicio")]
    public virtual DetalleFactura DetalleFactura { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("DetalleFacturaServicios")]
    public virtual Servicio Servicio { get; set; } = null!;
}
