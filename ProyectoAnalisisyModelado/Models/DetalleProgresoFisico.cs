namespace ProyectoAnalisisyModelado.Models;

public class DetalleProgresoFisico
{
    public long RegistroProgresoFisicoId { get; set; }
    public short TipoMedicionFisicaId { get; set; }
    public decimal Valor { get; set; }
    public RegistroProgresoFisico Registro { get; set; } = null!;
    public TipoMedicionFisica TipoMedicion { get; set; } = null!;
}