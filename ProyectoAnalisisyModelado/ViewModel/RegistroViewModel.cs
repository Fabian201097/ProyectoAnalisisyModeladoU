using System.ComponentModel.DataAnnotations;

namespace ProyectoAnalisisyModelado.ViewModels
{
    public class RegistroViewModel
    {
        // Campos requeridos por WellnessHub_Dev.Persona.
        [Required(ErrorMessage = "Seleccioná un tipo de identificación.")]
        [Range(1, 255, ErrorMessage = "Seleccioná un tipo de identificación válido.")]
        public byte TipoIdentificacionId { get; set; }

        [Required(ErrorMessage = "El número de identificación es obligatorio.")]
        [StringLength(30)]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50)]
        public string NombreCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100)]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [StringLength(100)]
        public string CorreoCliente { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Ingresa un teléfono válido.")]
        [StringLength(20)]
        public string? TelefonoCliente { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaNacimientoCliente { get; set; }

        [StringLength(20)]
        public string? GeneroCliente { get; set; }

        [StringLength(200)]
        public string? DireccionCliente { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma tu contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}