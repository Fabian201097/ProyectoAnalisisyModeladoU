namespace ProyectoAnalisisyModelado.Models;

// SCRUM-49: información profesional de la cuenta con rol Colaborador.
public class PerfilInstructor
{
    public string UsuarioId { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public string? Certificaciones { get; set; }
    public byte[]? FotoBytes { get; set; }
    public string? FotoMime { get; set; }
    public DateTime FechaActualizacion { get; set; }
}
