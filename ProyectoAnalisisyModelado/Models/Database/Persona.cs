using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Persona")]
[Index("TipoIdentificacionId", "NumeroIdentificacion", Name = "UQ_Persona_Identificacion", IsUnique = true)]
public partial class Persona
{
    [Key]
    public int PersonaId { get; set; }

    public string? UsuarioId { get; set; }

    public byte TipoIdentificacionId { get; set; }

    [StringLength(30)]
    public string NumeroIdentificacion { get; set; } = null!;

    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    [StringLength(80)]
    public string PrimerApellido { get; set; } = null!;

    [StringLength(80)]
    public string? SegundoApellido { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [StringLength(25)]
    public string? Telefono { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Persona")]
    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    [InverseProperty("ClienteNavigation")]
    public virtual Cliente? Cliente { get; set; }

    [InverseProperty("ColaboradorNavigation")]
    public virtual Colaborador? Colaborador { get; set; }

    [InverseProperty("AutorPersona")]
    public virtual ICollection<MensajeConsultum> MensajeConsulta { get; set; } = new List<MensajeConsultum>();

    [InverseProperty("Persona")]
    public virtual ICollection<Notificacion> Notificacions { get; set; } = new List<Notificacion>();

    [ForeignKey("TipoIdentificacionId")]
    [InverseProperty("Personas")]
    public virtual TipoIdentificacion TipoIdentificacion { get; set; } = null!;
}
