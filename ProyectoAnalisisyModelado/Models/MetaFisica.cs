namespace ProyectoAnalisisyModelado.Models;

public class MetaFisica
{
    public long MetaFisicaId { get; set; }
    public int ClienteId { get; set; }
    public short TipoMedicionFisicaId { get; set; }
    public byte EstadoMetaFisicaId { get; set; }
    public decimal ValorObjetivo { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaObjetivo { get; set; }
    public DateTime? FechaCumplimiento { get; set; }
    public string? UsuarioId { get; set; }
    public string? Observacion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public TipoMedicionFisica TipoMedicion { get; set; } = null!;
    public EstadoMetaFisica Estado { get; set; } = null!;
}