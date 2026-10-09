using Microsoft.AspNetCore.Identity;

namespace ProyectoAnalisisyModelado.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        // Relación con ASP.NET Identity
        public string IdUsuario { get; set; } = string.Empty;

        public virtual IdentityUser Usuario { get; set; } = null!;

        public string NombreCliente { get; set; } = string.Empty;

        public string ApellidosCliente { get; set; } = string.Empty;

        public string CorreoCliente { get; set; } = string.Empty;

        public string? TelefonoCliente { get; set; }

        public DateTime? FechaNacimientoCliente { get; set; }

        public string? GeneroCliente { get; set; }

        public string? DireccionCliente { get; set; }

        public bool CuentaActiva { get; set; }

        // Relación con las membresías
        public virtual ICollection<ClienteMembresia> ClienteMembresias
        {
            get;
            set;
        } = new List<ClienteMembresia>();
    }
}