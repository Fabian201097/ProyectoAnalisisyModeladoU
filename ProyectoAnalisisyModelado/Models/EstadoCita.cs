namespace ProyectoAnalisisyModelado.Models;

public class EstadoCita
{
	public byte EstadoCitaId { get; set; }
	public string Codigo { get; set; } = string.Empty;
	public string Nombre { get; set; } = string.Empty;
	public bool EsEstadoFinal { get; set; }
	public bool Activo { get; set; }
}
