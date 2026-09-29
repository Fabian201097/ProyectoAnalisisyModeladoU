using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("NotaExpedienteSalud")]
[Index("ExpedienteSaludId", "FechaNota", Name = "IX_NotaExpedienteSalud_Expediente_Fecha")]
public partial class NotaExpedienteSalud
{
    [Key]
    public long NotaExpedienteSaludId { get; set; }

    public long ExpedienteSaludId { get; set; }

    public int ColaboradorId { get; set; }

    [Precision(0)]
    public DateTime FechaNota { get; set; }

    [StringLength(2000)]
    public string Nota { get; set; } = null!;

    [ForeignKey("ColaboradorId")]
    [InverseProperty("NotaExpedienteSaluds")]
    public virtual Colaborador Colaborador { get; set; } = null!;

    [ForeignKey("ExpedienteSaludId")]
    [InverseProperty("NotaExpedienteSaluds")]
    public virtual ExpedienteSalud ExpedienteSalud { get; set; } = null!;
}
