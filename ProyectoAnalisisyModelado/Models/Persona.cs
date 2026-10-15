namespace ProyectoAnalisisyModelado.Models;
public class Persona
{
    public int PersonaId { get; set; }
    public string? UsuarioId { get; set; }
    public byte TipoIdentificacionId { get; set; }
    public string NumeroIdentificacion { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string PrimerApellido { get; set; } = "";
    public string? SegundoApellido { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Telefono { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Activo { get; set; }
}
