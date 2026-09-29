using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Notificacion")]
[Index("PersonaId", "FechaCreacion", Name = "IX_Notificacion_Persona_Fecha", IsDescending = new[] { false, true })]
public partial class Notificacion
{
    [Key]
    public long NotificacionId { get; set; }

    public int PersonaId { get; set; }

    public short TipoNotificacionId { get; set; }

    [StringLength(150)]
    public string Titulo { get; set; } = null!;

    [StringLength(1000)]
    public string Mensaje { get; set; } = null!;

    [Precision(0)]
    public DateTime? FechaProgramada { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaLeida { get; set; }

    public bool Activa { get; set; }

    [InverseProperty("Notificacion")]
    public virtual ICollection<NotificacionEnvio> NotificacionEnvios { get; set; } = new List<NotificacionEnvio>();

    [ForeignKey("PersonaId")]
    [InverseProperty("Notificacions")]
    public virtual Persona Persona { get; set; } = null!;

    [ForeignKey("TipoNotificacionId")]
    [InverseProperty("Notificacions")]
    public virtual TipoNotificacion TipoNotificacion { get; set; } = null!;
}
