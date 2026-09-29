using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("RegistroProgresoFisicoId", "TipoMedicionFisicaId")]
[Table("DetalleProgresoFisico")]
[Index("TipoMedicionFisicaId", "RegistroProgresoFisicoId", Name = "IX_DetalleProgresoFisico_Tipo")]
public partial class DetalleProgresoFisico
{
    [Key]
    public long RegistroProgresoFisicoId { get; set; }

    [Key]
    public short TipoMedicionFisicaId { get; set; }

    [Column(TypeName = "decimal(10, 3)")]
    public decimal Valor { get; set; }

    [ForeignKey("RegistroProgresoFisicoId")]
    [InverseProperty("DetalleProgresoFisicos")]
    public virtual RegistroProgresoFisico RegistroProgresoFisico { get; set; } = null!;

    [ForeignKey("TipoMedicionFisicaId")]
    [InverseProperty("DetalleProgresoFisicos")]
    public virtual TipoMedicionFisica TipoMedicionFisica { get; set; } = null!;
}
