using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoNotificacion")]
[Index("Codigo", Name = "UQ_TipoNotificacion_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoNotificacion_Nombre", IsUnique = true)]
public partial class TipoNotificacion
{
    [Key]
    public short TipoNotificacionId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("TipoNotificacion")]
    public virtual ICollection<Notificacion> Notificacions { get; set; } = new List<Notificacion>();
}
