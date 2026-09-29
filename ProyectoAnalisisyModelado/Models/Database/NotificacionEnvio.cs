using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("NotificacionEnvio")]
[Index("EstadoEnvioNotificacionId", "FechaIntento", Name = "IX_NotificacionEnvio_Estado")]
[Index("NotificacionId", "CanalNotificacionId", Name = "UQ_NotificacionEnvio_NotificacionCanal", IsUnique = true)]
public partial class NotificacionEnvio
{
    [Key]
    public long NotificacionEnvioId { get; set; }

    public long NotificacionId { get; set; }

    public byte CanalNotificacionId { get; set; }

    public byte EstadoEnvioNotificacionId { get; set; }

    [Precision(0)]
    public DateTime? FechaIntento { get; set; }

    [Precision(0)]
    public DateTime? FechaEnvio { get; set; }

    public short NumeroIntentos { get; set; }

    [StringLength(1000)]
    public string? DetalleError { get; set; }

    [ForeignKey("CanalNotificacionId")]
    [InverseProperty("NotificacionEnvios")]
    public virtual CanalNotificacion CanalNotificacion { get; set; } = null!;

    [ForeignKey("EstadoEnvioNotificacionId")]
    [InverseProperty("NotificacionEnvios")]
    public virtual EstadoEnvioNotificacion EstadoEnvioNotificacion { get; set; } = null!;

    [ForeignKey("NotificacionId")]
    [InverseProperty("NotificacionEnvios")]
    public virtual Notificacion Notificacion { get; set; } = null!;
}
