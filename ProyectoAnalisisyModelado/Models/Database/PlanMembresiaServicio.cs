using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[PrimaryKey("PlanMembresiaId", "ServicioId")]
[Table("PlanMembresiaServicio")]
[Index("ServicioId", Name = "IX_PlanMembresiaServicio_Servicio")]
public partial class PlanMembresiaServicio
{
    [Key]
    public int PlanMembresiaId { get; set; }

    [Key]
    public int ServicioId { get; set; }

    public short? CantidadIncluida { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("PlanMembresiaId")]
    [InverseProperty("PlanMembresiaServicios")]
    public virtual PlanMembresium PlanMembresia { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("PlanMembresiaServicios")]
    public virtual Servicio Servicio { get; set; } = null!;
}
