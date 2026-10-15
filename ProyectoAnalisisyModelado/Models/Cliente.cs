namespace ProyectoAnalisisyModelado.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public string? IdUsuario { get; set; }
    public string NombreCliente { get; set; } = "";
    public string ApellidosCliente { get; set; } = "";
    public string CorreoCliente { get; set; } = "";
    public string? TelefonoCliente { get; set; }
    public DateTime? FechaNacimientoCliente { get; set; }
    public string? GeneroCliente { get; set; }
    public string? DireccionCliente { get; set; }
    public bool CuentaActiva { get; set; }
    public virtual ICollection<ClienteMembresia> ClienteMembresias { get; set; } = new List<ClienteMembresia>();
}
