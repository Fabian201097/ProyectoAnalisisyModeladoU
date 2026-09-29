using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("ColaboradorId", "ServicioId")]
[Table("ColaboradorServicio")]
[Index("ServicioId", Name = "IX_ColaboradorServicio_ServicioId")]
public partial class ColaboradorServicio
{
    [Key]
    public int ColaboradorId { get; set; }

    [Key]
    public int ServicioId { get; set; }

    public bool Activo { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    [InverseProperty("ColaboradorServicio")]
    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    [ForeignKey("ColaboradorId")]
    [InverseProperty("ColaboradorServicios")]
    public virtual Colaborador Colaborador { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("ColaboradorServicios")]
    public virtual Servicio Servicio { get; set; } = null!;
}
