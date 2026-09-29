using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("AntecedenteSalud")]
[Index("ExpedienteSaludId", "TipoAntecedenteSaludId", Name = "IX_AntecedenteSalud_Expediente_Tipo")]
public partial class AntecedenteSalud
{
    [Key]
    public long AntecedenteSaludId { get; set; }

    public long ExpedienteSaludId { get; set; }

    public byte TipoAntecedenteSaludId { get; set; }

    [StringLength(500)]
    public string Descripcion { get; set; } = null!;

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool Vigente { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [ForeignKey("ExpedienteSaludId")]
    [InverseProperty("AntecedenteSaluds")]
    public virtual ExpedienteSalud ExpedienteSalud { get; set; } = null!;

    [ForeignKey("TipoAntecedenteSaludId")]
    [InverseProperty("AntecedenteSaluds")]
    public virtual TipoAntecedenteSalud TipoAntecedenteSalud { get; set; } = null!;
}
