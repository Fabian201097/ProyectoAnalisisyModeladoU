using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoAntecedenteSalud")]
[Index("Codigo", Name = "UQ_TipoAntecedenteSalud_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoAntecedenteSalud_Nombre", IsUnique = true)]
public partial class TipoAntecedenteSalud
{
    [Key]
    public byte TipoAntecedenteSaludId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoAntecedenteSalud")]
    public virtual ICollection<AntecedenteSalud> AntecedenteSaluds { get; set; } = new List<AntecedenteSalud>();
}
