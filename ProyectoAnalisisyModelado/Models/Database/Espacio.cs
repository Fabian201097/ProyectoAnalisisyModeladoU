using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Espacio")]
[Index("Nombre", Name = "UQ_Espacio_Nombre", IsUnique = true)]
public partial class Espacio
{
    [Key]
    public short EspacioId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public short? CapacidadMaxima { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Espacio")]
    public virtual ICollection<SesionActividad> SesionActividads { get; set; } = new List<SesionActividad>();
}
