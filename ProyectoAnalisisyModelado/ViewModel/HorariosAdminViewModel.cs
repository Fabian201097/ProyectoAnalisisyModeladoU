using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-27: listados de la pantalla de configuración.
	public class EspacioListadoViewModel
	{
		public short EspacioId { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public string? Descripcion { get; set; }
		public short? CapacidadMaxima { get; set; }
		public bool Activo { get; set; }
	}

	public class HorarioListadoViewModel
	{
		public int HorarioColaboradorId { get; set; }
		public string Colaborador { get; set; } = string.Empty;
		public string Dia { get; set; } = string.Empty;
		public TimeSpan HoraInicio { get; set; }
		public TimeSpan HoraFin { get; set; }
		public DateTime? VigenteDesde { get; set; }
		public DateTime? VigenteHasta { get; set; }
		public bool Activo { get; set; }
		public string Servicios { get; set; } = string.Empty;
	}

	public class HorariosAdminViewModel
	{
		public int? ColaboradorId { get; set; }
		public List<EspacioListadoViewModel> Espacios { get; set; } = new();
		public List<HorarioListadoViewModel> Horarios { get; set; } = new();
		public List<SelectListItem> Colaboradores { get; set; } = new();
	}

	public class EspacioFormViewModel
	{
		public short EspacioId { get; set; }

		[Required(ErrorMessage = "Ingresá el nombre del espacio.")]
		[StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
		[Display(Name = "Nombre")]
		public string Nombre { get; set; } = string.Empty;

		[StringLength(300, ErrorMessage = "La descripción no puede superar 300 caracteres.")]
		[Display(Name = "Descripción")]
		public string? Descripcion { get; set; }

		[Range(1, 1000, ErrorMessage = "La capacidad debe estar entre 1 y 1000 personas.")]
		[Display(Name = "Capacidad máxima")]
		public short? CapacidadMaxima { get; set; }

		[Display(Name = "Espacio activo")]
		public bool Activo { get; set; } = true;
	}

	public class HorarioFormViewModel
	{
		public int HorarioColaboradorId { get; set; }

		[Required(ErrorMessage = "Seleccioná el colaborador.")]
		[Display(Name = "Colaborador")]
		public int? ColaboradorId { get; set; }

		[Required(ErrorMessage = "Seleccioná el día de la semana.")]
		[Display(Name = "Día de la semana")]
		public byte? DiaSemana { get; set; }

		[Required(ErrorMessage = "Ingresá la hora de inicio.")]
		[Display(Name = "Hora de inicio")]
		public TimeSpan? HoraInicio { get; set; }

		[Required(ErrorMessage = "Ingresá la hora de fin.")]
		[Display(Name = "Hora de fin")]
		public TimeSpan? HoraFin { get; set; }

		[DataType(DataType.Date)]
		[Display(Name = "Vigente desde")]
		public DateTime? VigenteDesde { get; set; }

		[DataType(DataType.Date)]
		[Display(Name = "Vigente hasta")]
		public DateTime? VigenteHasta { get; set; }

		[Display(Name = "Horario activo")]
		public bool Activo { get; set; } = true;

		public List<SelectListItem> Colaboradores { get; set; } = new();
		public List<SelectListItem> Dias { get; set; } = new();
	}
}
