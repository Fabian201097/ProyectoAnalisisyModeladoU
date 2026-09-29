using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("TipoMedicionFisica")]
[Index("Codigo", Name = "UQ_TipoMedicionFisica_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_TipoMedicionFisica_Nombre", IsUnique = true)]
public partial class TipoMedicionFisica
{
    [Key]
    public short TipoMedicionFisicaId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(20)]
    public string UnidadMedida { get; set; } = null!;

    public bool Activo { get; set; }

    [InverseProperty("TipoMedicionFisica")]
    public virtual ICollection<DetalleProgresoFisico> DetalleProgresoFisicos { get; set; } = new List<DetalleProgresoFisico>();

    [InverseProperty("TipoMedicionFisica")]
    public virtual ICollection<MetaFisica> MetaFisicas { get; set; } = new List<MetaFisica>();
}
