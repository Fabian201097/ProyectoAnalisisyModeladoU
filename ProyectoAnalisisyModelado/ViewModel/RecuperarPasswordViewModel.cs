using System.ComponentModel.DataAnnotations;

namespace ProyectoAnalisisyModelado.ViewModels
{
	// SCRUM-9: paso 1, el cliente pide el enlace con su correo.
	public class RecuperarPasswordViewModel
	{
		[Required(ErrorMessage = "Ingresá tu correo electrónico.")]
		[EmailAddress(ErrorMessage = "Ingresá un correo válido.")]
		[StringLength(100)]
		[Display(Name = "Correo electrónico")]
		public string Correo { get; set; } = string.Empty;
	}

	// SCRUM-9: paso 2, define la nueva contraseña con el token recibido por correo.
	public class RestablecerPasswordViewModel
	{
		[Required]
		public string Correo { get; set; } = string.Empty;

		[Required]
		public string Token { get; set; } = string.Empty;

		[Required(ErrorMessage = "Ingresá la nueva contraseña.")]
		[DataType(DataType.Password)]
		[Display(Name = "Nueva contraseña")]
		public string Password { get; set; } = string.Empty;

		[Required(ErrorMessage = "Confirmá la nueva contraseña.")]
		[DataType(DataType.Password)]
		[Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
		[Display(Name = "Confirmar contraseña")]
		public string ConfirmarPassword { get; set; } = string.Empty;
	}
}
