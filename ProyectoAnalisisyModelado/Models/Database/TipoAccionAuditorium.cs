using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Codigo", Name = "UQ_TipoAccionAuditoria_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoAccionAuditoria_Nombre", IsUnique = true)]
public partial class TipoAccionAuditorium
{
    [Key]
    public byte TipoAccionAuditoriaId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoAccionAuditoria")]
    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();
}
