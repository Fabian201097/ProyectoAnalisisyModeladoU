namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-30: sesiones disponibles para el cliente.
	public class SesionClienteViewModel
	{
		public long SesionActividadId { get; set; }
		public string Actividad { get; set; } = string.Empty;
		public string? Descripcion { get; set; }
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string Espacio { get; set; } = string.Empty;
		public string Instructor { get; set; } = string.Empty;
		public short CupoMaximo { get; set; }
		public int CuposDisponibles { get; set; }

		// Datos de la inscripción activa del cliente en esta sesión (si tiene).
		public bool YaInscrito { get; set; }
		public bool EnListaEspera { get; set; }
		public bool Llena => CuposDisponibles <= 0;
	}

	public class MiInscripcionViewModel
	{
		public long InscripcionActividadId { get; set; }
		public string Actividad { get; set; } = string.Empty;
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string Estado { get; set; } = string.Empty;
		public bool EsListaEspera { get; set; }
	}

	public class ActividadesClienteViewModel
	{
		public List<SesionClienteViewModel> Sesiones { get; set; } = new();
		public List<MiInscripcionViewModel> MisInscripciones { get; set; } = new();
	}
}
