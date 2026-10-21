using System.ComponentModel.DataAnnotations;

namespace ProyectoAnalisisyModelado.ViewModel
{
    public class PerfilViewModel
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "Ingresá tu nombre.")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres.")]
        [Display(Name = "Nombre")]
        public string NombreCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá tu primer apellido.")]
        [StringLength(80, ErrorMessage = "El primer apellido no puede superar 80 caracteres.")]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "El segundo apellido no puede superar 80 caracteres.")]
        [Display(Name = "Segundo apellido")]
        public string? SegundoApellido { get; set; }

        // Datos de solo lectura / presentación.
        public string ApellidosCliente { get; set; } = string.Empty;
        public string CorreoCliente { get; set; } = string.Empty;

        [StringLength(25, ErrorMessage = "El teléfono no puede superar 25 caracteres.")]
        [Display(Name = "Teléfono")]
        public string? TelefonoCliente { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimientoCliente { get; set; }

        // Se mantienen para compatibilidad; no se editan porque no están mapeados en Azure.
        public string? GeneroCliente { get; set; }
        public string? DireccionCliente { get; set; }

        public string? NombreMembresia { get; set; }
        public string? EstadoMembresia { get; set; }
        public DateTime? FechaInicioMembresia { get; set; }
        public DateTime? FechaVencimientoMembresia { get; set; }
    }
}
