using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("HorarioColaborador")]
[Index("ColaboradorId", "DiaSemana", Name = "IX_HorarioColaborador_Colaborador_Dia")]
public partial class HorarioColaborador
{
    [Key]
    public int HorarioColaboradorId { get; set; }

    public int ColaboradorId { get; set; }

    public byte DiaSemana { get; set; }

    [Precision(0)]
    public TimeOnly HoraInicio { get; set; }

    [Precision(0)]
    public TimeOnly HoraFin { get; set; }

    public DateOnly? VigenteDesde { get; set; }

    public DateOnly? VigenteHasta { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("ColaboradorId")]
    [InverseProperty("HorarioColaboradors")]
    public virtual Colaborador Colaborador { get; set; } = null!;
}
