using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoInscripcionActividad")]
[Index("Codigo", Name = "UQ_EstadoInscripcionActividad_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoInscripcionActividad_Nombre", IsUnique = true)]
public partial class EstadoInscripcionActividad
{
    [Key]
    public byte EstadoInscripcionActividadId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool CuentaCupo { get; set; }

    public bool EsListaEspera { get; set; }

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoInscripcionActividad")]
    public virtual ICollection<HistorialEstadoInscripcion> HistorialEstadoInscripcions { get; set; } = new List<HistorialEstadoInscripcion>();

    [InverseProperty("EstadoInscripcionActividad")]
    public virtual ICollection<InscripcionActividad> InscripcionActividads { get; set; } = new List<InscripcionActividad>();
}
