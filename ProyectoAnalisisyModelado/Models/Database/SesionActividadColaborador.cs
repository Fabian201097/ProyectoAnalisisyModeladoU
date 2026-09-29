using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("SesionActividadId", "ColaboradorId")]
[Table("SesionActividadColaborador")]
[Index("ColaboradorId", "SesionActividadId", Name = "IX_SesionActividadColaborador_Colaborador")]
public partial class SesionActividadColaborador
{
    [Key]
    public long SesionActividadId { get; set; }

    [Key]
    public int ColaboradorId { get; set; }

    public bool EsResponsable { get; set; }

    [ForeignKey("ColaboradorId")]
    [InverseProperty("SesionActividadColaboradors")]
    public virtual Colaborador Colaborador { get; set; } = null!;

    [ForeignKey("SesionActividadId")]
    [InverseProperty("SesionActividadColaboradors")]
    public virtual SesionActividad SesionActividad { get; set; } = null!;
}
