namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-10: datos de la sesión del usuario que está conectado.
	public class MiSesionViewModel
	{
		public string Correo { get; set; } = string.Empty;
		public string Roles { get; set; } = string.Empty;
		public DateTime? InicioSesion { get; set; }
		public DateTime? ExpiraSesion { get; set; }
		public bool Persistente { get; set; }
	}

	// SCRUM-10: fila del listado de cuentas que ve el administrador.
	public class SesionUsuarioViewModel
	{
		public string UsuarioId { get; set; } = string.Empty;
		public string Correo { get; set; } = string.Empty;
		public string Nombre { get; set; } = string.Empty;
		public string Roles { get; set; } = string.Empty;
		public bool Bloqueada { get; set; }
		public bool EsCuentaActual { get; set; }
	}

	public class SesionesUsuariosViewModel
	{
		public string? Buscar { get; set; }
		public List<SesionUsuarioViewModel> Usuarios { get; set; } = new();
	}
}
