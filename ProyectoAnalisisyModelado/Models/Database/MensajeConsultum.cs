using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("ConsultaId", "FechaMensaje", Name = "IX_MensajeConsulta_Consulta_Fecha")]
public partial class MensajeConsultum
{
    [Key]
    public long MensajeConsultaId { get; set; }

    public long ConsultaId { get; set; }

    public int? AutorPersonaId { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(2000)]
    public string Mensaje { get; set; } = null!;

    [Precision(0)]
    public DateTime FechaMensaje { get; set; }

    [ForeignKey("AutorPersonaId")]
    [InverseProperty("MensajeConsulta")]
    public virtual Persona? AutorPersona { get; set; }

    [ForeignKey("ConsultaId")]
    [InverseProperty("MensajeConsulta")]
    public virtual Consultum Consulta { get; set; } = null!;
}
