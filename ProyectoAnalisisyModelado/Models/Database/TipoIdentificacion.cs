using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoIdentificacion")]
[Index("Codigo", Name = "UQ_TipoIdentificacion_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoIdentificacion_Nombre", IsUnique = true)]
public partial class TipoIdentificacion
{
    [Key]
    public byte TipoIdentificacionId { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoIdentificacion")]
    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
