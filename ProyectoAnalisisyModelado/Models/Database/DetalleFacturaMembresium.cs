using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("MembresiaClienteId", Name = "IX_DetalleFacturaMembresia_Membresia")]
public partial class DetalleFacturaMembresium
{
    [Key]
    public long DetalleFacturaId { get; set; }

    public long MembresiaClienteId { get; set; }

    [ForeignKey("DetalleFacturaId")]
    [InverseProperty("DetalleFacturaMembresium")]
    public virtual DetalleFactura DetalleFactura { get; set; } = null!;

    [ForeignKey("MembresiaClienteId")]
    [InverseProperty("DetalleFacturaMembresia")]
    public virtual MembresiaCliente MembresiaCliente { get; set; } = null!;
}
