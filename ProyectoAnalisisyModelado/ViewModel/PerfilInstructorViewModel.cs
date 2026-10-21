using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProyectoAnalisisyModelado.ViewModels;

public class EditarPerfilInstructorViewModel
{
    public string UsuarioId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indicá tu especialidad profesional.")]
    [StringLength(120, ErrorMessage = "La especialidad no puede superar 120 caracteres.")]
    [Display(Name = "Especialidad")]
    public string Especialidad { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "El texto de certificaciones no puede superar 2000 caracteres.")]
    [Display(Name = "Certificaciones y formación")]
    public string? Certificaciones { get; set; }

    [Display(Name = "Fotografía profesional")]
    public IFormFile? Foto { get; set; }
    public bool TieneFoto { get; set; }
}

public class InstructorListadoViewModel
{
    public string UsuarioId { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
    public bool TieneFoto { get; set; }
}

public class InstructorDetalleViewModel : InstructorListadoViewModel
{
    public string? Certificaciones { get; set; }
}
