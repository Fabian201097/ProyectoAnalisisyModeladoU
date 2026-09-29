using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Colaborador")]
public partial class Colaborador
{
    [Key]
    public int ColaboradorId { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    [StringLength(500)]
    public string? DescripcionProfesional { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Colaborador")]
    public virtual ICollection<BloqueoHorario> BloqueoHorarios { get; set; } = new List<BloqueoHorario>();

    [InverseProperty("Colaborador")]
    public virtual ICollection<ColaboradorEspecialidad> ColaboradorEspecialidads { get; set; } = new List<ColaboradorEspecialidad>();

    [ForeignKey("ColaboradorId")]
    [InverseProperty("Colaborador")]
    public virtual Persona ColaboradorNavigation { get; set; } = null!;

    [InverseProperty("Colaborador")]
    public virtual ICollection<ColaboradorServicio> ColaboradorServicios { get; set; } = new List<ColaboradorServicio>();

    [InverseProperty("Colaborador")]
    public virtual ICollection<ConsultaAsignacion> ConsultaAsignacions { get; set; } = new List<ConsultaAsignacion>();

    [InverseProperty("Colaborador")]
    public virtual ICollection<HorarioColaborador> HorarioColaboradors { get; set; } = new List<HorarioColaborador>();

    [InverseProperty("Colaborador")]
    public virtual ICollection<NotaExpedienteSalud> NotaExpedienteSaluds { get; set; } = new List<NotaExpedienteSalud>();

    [InverseProperty("Nutricionista")]
    public virtual ICollection<PlanNutricional> PlanNutricionals { get; set; } = new List<PlanNutricional>();

    [InverseProperty("AutorColaborador")]
    public virtual ICollection<Recurso> Recursos { get; set; } = new List<Recurso>();

    [InverseProperty("Colaborador")]
    public virtual ICollection<SesionActividadColaborador> SesionActividadColaboradors { get; set; } = new List<SesionActividadColaborador>();
}
