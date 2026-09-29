using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Especialidad")]
[Index("Nombre", Name = "UQ_Especialidad_Nombre", IsUnique = true)]
public partial class Especialidad
{
    [Key]
    public short EspecialidadId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Especialidad")]
    public virtual ICollection<ColaboradorEspecialidad> ColaboradorEspecialidads { get; set; } = new List<ColaboradorEspecialidad>();
}
