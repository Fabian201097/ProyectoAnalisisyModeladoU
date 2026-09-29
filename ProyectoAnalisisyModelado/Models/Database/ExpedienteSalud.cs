using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("ExpedienteSalud")]
[Index("ClienteId", Name = "UQ_ExpedienteSalud_Cliente", IsUnique = true)]
public partial class ExpedienteSalud
{
    [Key]
    public long ExpedienteSaludId { get; set; }

    public int ClienteId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? TipoSangre { get; set; }

    [StringLength(150)]
    public string? ContactoEmergenciaNombre { get; set; }

    [StringLength(25)]
    public string? ContactoEmergenciaTelefono { get; set; }

    [StringLength(1000)]
    public string? ObservacionGeneral { get; set; }

    [Precision(0)]
    public DateTime FechaApertura { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("ExpedienteSalud")]
    public virtual ICollection<AntecedenteSalud> AntecedenteSaluds { get; set; } = new List<AntecedenteSalud>();

    [ForeignKey("ClienteId")]
    [InverseProperty("ExpedienteSalud")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("ExpedienteSalud")]
    public virtual ICollection<NotaExpedienteSalud> NotaExpedienteSaluds { get; set; } = new List<NotaExpedienteSalud>();
}
