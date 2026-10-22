using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-29: administración de actividades y clases grupales.
	public class ActividadListadoViewModel
	{
		public int ActividadId { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public string? Descripcion { get; set; }
		public short? DuracionMinutos { get; set; }
		public bool Activo { get; set; }
		public int SesionesProgramadas { get; set; }
	}

	public class ActividadFormViewModel
	{
		public int ActividadId { get; set; }

		[Required(ErrorMessage = "Ingresá el nombre de la actividad.")]
		[StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
		[Display(Name = "Nombre")]
		public string Nombre { get; set; } = string.Empty;

		[StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
		[Display(Name = "Descripción")]
		public string? Descripcion { get; set; }

		[Range(5, 600, ErrorMessage = "La duración debe estar entre 5 y 600 minutos.")]
		[Display(Name = "Duración (minutos)")]
		public short? DuracionMinutos { get; set; }

		[Display(Name = "Actividad activa")]
		public bool Activo { get; set; } = true;
	}

	public class SesionListadoViewModel
	{
		public long SesionActividadId { get; set; }
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string Espacio { get; set; } = string.Empty;
		public string Responsable { get; set; } = string.Empty;
		public short CupoMaximo { get; set; }
		public int CuposOcupados { get; set; }
		public int EnEspera { get; set; }
		public string Estado { get; set; } = string.Empty;
		public bool EsEstadoFinal { get; set; }
	}

	public class SesionesActividadViewModel
	{
		public int ActividadId { get; set; }
		public string ActividadNombre { get; set; } = string.Empty;
		public bool IncluirPasadas { get; set; }
		public List<SesionListadoViewModel> Sesiones { get; set; } = new();
	}

	public class SesionFormViewModel
	{
		public long SesionActividadId { get; set; }
		public int ActividadId { get; set; }
		// Solo para mostrar; se vuelve a leer de la BD en el POST.
		public string? ActividadNombre { get; set; }

		[Required(ErrorMessage = "Ingresá la fecha y hora de inicio.")]
		[Display(Name = "Inicio")]
		public DateTime? FechaHoraInicio { get; set; }

		[Required(ErrorMessage = "Ingresá la fecha y hora de fin.")]
		[Display(Name = "Fin")]
		public DateTime? FechaHoraFin { get; set; }

		[Display(Name = "Espacio físico")]
		public short? EspacioId { get; set; }

		[Required(ErrorMessage = "Ingresá el cupo máximo.")]
		[Range(1, 500, ErrorMessage = "El cupo debe estar entre 1 y 500.")]
		[Display(Name = "Cupo máximo")]
		public short? CupoMaximo { get; set; }

		[StringLength(500, ErrorMessage = "La observación no puede superar 500 caracteres.")]
		[Display(Name = "Observación")]
		public string? Observacion { get; set; }

		[Required(ErrorMessage = "Seleccioná el instructor responsable.")]
		[Display(Name = "Instructor responsable")]
		public int? ResponsableId { get; set; }

		[Display(Name = "Instructores de apoyo")]
		public List<int> ApoyoIds { get; set; } = new();

		public List<SelectListItem> Espacios { get; set; } = new();
		public List<SelectListItem> Colaboradores { get; set; } = new();
	}

	public class InscritoSesionViewModel
	{
		public string Cliente { get; set; } = string.Empty;
		public string Estado { get; set; } = string.Empty;
		public bool CuentaCupo { get; set; }
		public bool EsListaEspera { get; set; }
		public DateTime FechaInscripcion { get; set; }
	}

	public class InscritosSesionViewModel
	{
		public long SesionActividadId { get; set; }
		public int ActividadId { get; set; }
		public string Actividad { get; set; } = string.Empty;
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public short CupoMaximo { get; set; }
		public List<InscritoSesionViewModel> Inscritos { get; set; } = new();
	}
}
