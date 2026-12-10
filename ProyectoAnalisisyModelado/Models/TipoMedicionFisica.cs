namespace ProyectoAnalisisyModelado.Models;

public class TipoMedicionFisica
{
    public short TipoMedicionFisicaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public bool Activo { get; set; }
}