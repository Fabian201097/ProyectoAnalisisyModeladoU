using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("CanalNotificacion")]
[Index("Codigo", Name = "UQ_CanalNotificacion_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_CanalNotificacion_Nombre", IsUnique = true)]
public partial class CanalNotificacion
{
    [Key]
    public byte CanalNotificacionId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("CanalNotificacion")]
    public virtual ICollection<NotificacionEnvio> NotificacionEnvios { get; set; } = new List<NotificacionEnvio>();
}
