using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoEnvioNotificacion")]
[Index("Codigo", Name = "UQ_EstadoEnvioNotificacion_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoEnvioNotificacion_Nombre", IsUnique = true)]
public partial class EstadoEnvioNotificacion
{
    [Key]
    public byte EstadoEnvioNotificacionId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoEnvioNotificacion")]
    public virtual ICollection<NotificacionEnvio> NotificacionEnvios { get; set; } = new List<NotificacionEnvio>();
}
