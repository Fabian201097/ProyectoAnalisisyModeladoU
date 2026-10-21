using System.ComponentModel.DataAnnotations;

namespace ProyectoAnalisisyModelado.ViewModels
{
    // SCRUM-48: datos para el listado de usuarios (solo lectura).
    public class UsuarioListadoViewModel
    {
        public string UsuarioId { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string NombreMostrar { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public class UsuariosAdminViewModel
    {
        public string? Buscar { get; set; }
        public List<UsuarioListadoViewModel> Usuarios { get; set; } = new();
    }

    // SCRUM-48: solo los campos autorizados para editar.
    // Correo y roles no se modifican en esta historia.
    public class EditarUsuarioAdminViewModel
    {
        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool EsCliente { get; set; }

        [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres.")]
        [Display(Name = "Nombre")]
        public string? Nombre { get; set; }

        [StringLength(80, ErrorMessage = "El primer apellido no puede superar 80 caracteres.")]
        [Display(Name = "Primer apellido")]
        public string? PrimerApellido { get; set; }

        [StringLength(80, ErrorMessage = "El segundo apellido no puede superar 80 caracteres.")]
        [Display(Name = "Segundo apellido")]
        public string? SegundoApellido { get; set; }

        // Administradores/colaboradores: el nombre está en un claim de Identity.
        [StringLength(161, ErrorMessage = "El nombre completo es demasiado largo.")]
        [Display(Name = "Nombre completo")]
        public string? NombreCompleto { get; set; }

        [StringLength(25, ErrorMessage = "El teléfono no puede superar 25 caracteres.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }
    }
}
