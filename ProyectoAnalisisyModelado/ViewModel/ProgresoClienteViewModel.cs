using System.ComponentModel.DataAnnotations;

namespace ProyectoAnalisisyModelado.ViewModel;

public class ProgresoClienteViewModel
{
    public List<MedicionDisponibleViewModel> TiposMedicion { get; set; } = new();
    public List<RegistroProgresoViewModel> Historial { get; set; } = new();
    public List<MetaFisicaViewModel> Metas { get; set; } = new();
    public List<MedicionActualViewModel> UltimasMediciones { get; set; } = new();
    public DateTime? FechaUltimoRegistro { get; set; }
}
public class MedicionDisponibleViewModel { public short Id { get; set; } public string Nombre { get; set; } = ""; public string Unidad { get; set; } = ""; }
public class MedicionInputViewModel { public short TipoMedicionFisicaId { get; set; } public decimal? Valor { get; set; } }
public class RegistrarProgresoViewModel { [StringLength(1000)] public string? Observacion { get; set; } public List<MedicionInputViewModel> Mediciones { get; set; } = new(); }
public class CrearMetaFisicaViewModel
{
    [Range(1, short.MaxValue)] public short TipoMedicionFisicaId { get; set; }
    [Range(typeof(decimal), "0.001", "9999999")] public decimal ValorObjetivo { get; set; }
    [DataType(DataType.Date)] public DateTime FechaInicio { get; set; } = DateTime.Today;
    [DataType(DataType.Date)] public DateTime? FechaObjetivo { get; set; }
    [StringLength(500)] public string? Observacion { get; set; }
}
public class RegistroProgresoViewModel { public long Id { get; set; } public DateTime Fecha { get; set; } public string? Observacion { get; set; } public List<DetalleProgresoViewModel> Detalles { get; set; } = new(); }
public class DetalleProgresoViewModel { public string Tipo { get; set; } = ""; public string Unidad { get; set; } = ""; public decimal Valor { get; set; } }
public class MetaFisicaViewModel { public long Id { get; set; } public string Tipo { get; set; } = ""; public string Unidad { get; set; } = ""; public decimal Objetivo { get; set; } public string Estado { get; set; } = ""; public DateTime Inicio { get; set; } public DateTime? FechaObjetivo { get; set; } public string? Observacion { get; set; } public decimal? ValorActual { get; set; } }
public class MedicionActualViewModel { public short TipoId { get; set; } public string Nombre { get; set; } = ""; public string Unidad { get; set; } = ""; public decimal Valor { get; set; } public decimal? Diferencia { get; set; } public string? Tendencia { get; set; } }