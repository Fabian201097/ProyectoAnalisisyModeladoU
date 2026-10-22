using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-26: fila del listado global de citas.
	public class CitaAdminItemViewModel
	{
		public long CitaId { get; set; }
		public string Cliente { get; set; } = string.Empty;
		public string Colaborador { get; set; } = string.Empty;
		public string Servicio { get; set; } = string.Empty;
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string Estado { get; set; } = string.Empty;
		public bool EsEstadoFinal { get; set; }
	}

	public class CitasAdminViewModel
	{
		public string? Buscar { get; set; }
		public byte? EstadoId { get; set; }
		public int? ColaboradorId { get; set; }
		public DateTime? Desde { get; set; }
		public DateTime? Hasta { get; set; }
		public bool LimiteAlcanzado { get; set; }
		public List<CitaAdminItemViewModel> Citas { get; set; } = new();
		public List<SelectListItem> Estados { get; set; } = new();
		public List<SelectListItem> Colaboradores { get; set; } = new();
	}

	public class CitaHistorialItemViewModel
	{
		public DateTime Fecha { get; set; }
		public string Estado { get; set; } = string.Empty;
		public string? Usuario { get; set; }
		public string? Observacion { get; set; }
	}

	public class CitaDetalleAdminViewModel
	{
		public long CitaId { get; set; }
		public string Cliente { get; set; } = string.Empty;
		public string Colaborador { get; set; } = string.Empty;
		public string Servicio { get; set; } = string.Empty;
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string Estado { get; set; } = string.Empty;
		public bool EsEstadoFinal { get; set; }
		public string? ObservacionCliente { get; set; }
		public string? MotivoCancelacion { get; set; }
		public List<CitaHistorialItemViewModel> Historial { get; set; } = new();
		public List<SelectListItem> EstadosDisponibles { get; set; } = new();
	}

	public class ReasignarCitaViewModel
	{
		public long CitaId { get; set; }

		// Solo lectura: se rellenan desde la BD, nunca desde el formulario.
		public string Cliente { get; set; } = string.Empty;
		public string Servicio { get; set; } = string.Empty;
		public DateTime Inicio { get; set; }
		public DateTime Fin { get; set; }
		public string ColaboradorActual { get; set; } = string.Empty;

		[Required(ErrorMessage = "Seleccioná el nuevo colaborador.")]
		[Display(Name = "Nuevo colaborador")]
		public int? NuevoColaboradorId { get; set; }

		[StringLength(300, ErrorMessage = "El motivo no puede superar 300 caracteres.")]
		[Display(Name = "Motivo de la reasignación")]
		public string? Observacion { get; set; }

		public List<SelectListItem> Colaboradores { get; set; } = new();
	}
}
