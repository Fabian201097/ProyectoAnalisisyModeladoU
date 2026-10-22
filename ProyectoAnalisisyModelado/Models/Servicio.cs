namespace ProyectoAnalisisyModelado.Models;

public class Servicio
{
	public int ServicioId { get; set; }
	public string Nombre { get; set; } = string.Empty;
	public string? Descripcion { get; set; }
	public short DuracionMinutos { get; set; }
	public decimal? Precio { get; set; }
	public bool RequiereCita { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaCreacion { get; set; }
}
