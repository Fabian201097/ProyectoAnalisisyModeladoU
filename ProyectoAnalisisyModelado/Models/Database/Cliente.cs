using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("Cliente")]
public partial class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Cliente")]
    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    [ForeignKey("ClienteId")]
    [InverseProperty("Cliente")]
    public virtual Persona ClienteNavigation { get; set; } = null!;

    [InverseProperty("Cliente")]
    public virtual ICollection<Consultum> Consulta { get; set; } = new List<Consultum>();

    [InverseProperty("Cliente")]
    public virtual ExpedienteSalud? ExpedienteSalud { get; set; }

    [InverseProperty("Cliente")]
    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    [InverseProperty("Cliente")]
    public virtual ICollection<InscripcionActividad> InscripcionActividads { get; set; } = new List<InscripcionActividad>();

    [InverseProperty("Cliente")]
    public virtual ICollection<MembresiaCliente> MembresiaClientes { get; set; } = new List<MembresiaCliente>();

    [InverseProperty("Cliente")]
    public virtual ICollection<MetaFisica> MetaFisicas { get; set; } = new List<MetaFisica>();

    [InverseProperty("Cliente")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    [InverseProperty("Cliente")]
    public virtual ICollection<PlanNutricional> PlanNutricionals { get; set; } = new List<PlanNutricional>();

    [InverseProperty("Cliente")]
    public virtual ICollection<RegistroProgresoFisico> RegistroProgresoFisicos { get; set; } = new List<RegistroProgresoFisico>();
}
