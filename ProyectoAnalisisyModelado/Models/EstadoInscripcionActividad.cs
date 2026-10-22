namespace ProyectoAnalisisyModelado.Models;

// CuentaCupo / EsListaEspera / EsEstadoFinal definen cómo se comporta cada estado.
public class EstadoInscripcionActividad
{
	public byte EstadoInscripcionActividadId { get; set; }
	public string Codigo { get; set; } = string.Empty;
	public string Nombre { get; set; } = string.Empty;
	public bool CuentaCupo { get; set; }
	public bool EsListaEspera { get; set; }
	public bool EsEstadoFinal { get; set; }
	public bool Activo { get; set; }
}
