using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoAnalisisyModelado.ViewModels;

public class RegistroUsuarioAdminViewModel
{
	[Required]
	public string Rol { get; set; } = "Cliente";

	[Required, StringLength(80)]
	public string Nombre { get; set; } = "";

	[Required, StringLength(80)]
	[Display(Name = "Primer apellido")]
	public string PrimerApellido { get; set; } = "";

	[StringLength(80)]
	[Display(Name = "Segundo apellido")]
	public string? SegundoApellido { get; set; }

	[Required, EmailAddress, StringLength(100)]
	public string Correo { get; set; } = "";

	[Phone, StringLength(25)]
	[Display(Name = "Teléfono")]
	public string? Telefono { get; set; }

	[Display(Name = "Tipo de identificación")]
	public byte? TipoIdentificacionId { get; set; }

	[StringLength(30)]
	[Display(Name = "Número de identificación")]
	public string? NumeroIdentificacion { get; set; }

	[DataType(DataType.Date)]
	[Display(Name = "Fecha de nacimiento")]
	public DateTime? FechaNacimiento { get; set; }

	[Required, DataType(DataType.Password)]
	[Display(Name = "Contraseña")]
	public string Password { get; set; } = "";

	[Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
	[Display(Name = "Confirmar contraseña")]
	public string ConfirmarPassword { get; set; } = "";

	[BindNever]
	public List<SelectListItem> TiposIdentificacion { get; set; } = new();
}
