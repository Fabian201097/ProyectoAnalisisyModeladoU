using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("RegistroProgresoFisico")]
[Index("ClienteId", "FechaRegistro", Name = "IX_RegistroProgresoFisico_Cliente_Fecha")]
public partial class RegistroProgresoFisico
{
    [Key]
    public long RegistroProgresoFisicoId { get; set; }

    public int ClienteId { get; set; }

    [Precision(0)]
    public DateTime FechaRegistro { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(1000)]
    public string? Observacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("RegistroProgresoFisicos")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("RegistroProgresoFisico")]
    public virtual ICollection<DetalleProgresoFisico> DetalleProgresoFisicos { get; set; } = new List<DetalleProgresoFisico>();
}
