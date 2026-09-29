using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("ColaboradorId", "EspecialidadId")]
[Table("ColaboradorEspecialidad")]
[Index("EspecialidadId", "ColaboradorId", Name = "IX_ColaboradorEspecialidad_Especialidad")]
public partial class ColaboradorEspecialidad
{
    [Key]
    public int ColaboradorId { get; set; }

    [Key]
    public short EspecialidadId { get; set; }

    public bool EsPrincipal { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    [ForeignKey("ColaboradorId")]
    [InverseProperty("ColaboradorEspecialidads")]
    public virtual Colaborador Colaborador { get; set; } = null!;

    [ForeignKey("EspecialidadId")]
    [InverseProperty("ColaboradorEspecialidads")]
    public virtual Especialidad Especialidad { get; set; } = null!;
}
