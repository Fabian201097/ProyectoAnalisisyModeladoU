using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("BloqueoHorario")]
[Index("ColaboradorId", "FechaInicio", "FechaFin", Name = "IX_BloqueoHorario_Colaborador_Fechas")]
public partial class BloqueoHorario
{
    [Key]
    public int BloqueoHorarioId { get; set; }

    public int ColaboradorId { get; set; }

    [Precision(0)]
    public DateTime FechaInicio { get; set; }

    [Precision(0)]
    public DateTime FechaFin { get; set; }

    [StringLength(250)]
    public string? Motivo { get; set; }

    public bool Activo { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [ForeignKey("ColaboradorId")]
    [InverseProperty("BloqueoHorarios")]
    public virtual Colaborador Colaborador { get; set; } = null!;
}
