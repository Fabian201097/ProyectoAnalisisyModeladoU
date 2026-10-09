namespace ProyectoAnalisisyModelado.ViewModel
{
    public class PerfilViewModel
    {
        public int IdCliente { get; set; }

        public string NombreCliente { get; set; } = string.Empty;

        public string ApellidosCliente { get; set; } = string.Empty;

        public string CorreoCliente { get; set; } = string.Empty;

        public string? TelefonoCliente { get; set; }

        public DateTime? FechaNacimientoCliente { get; set; }

        public string? GeneroCliente { get; set; }

        public string? DireccionCliente { get; set; }


        // Información de membresía
        public string? NombreMembresia { get; set; }

        public string? EstadoMembresia { get; set; }

        public DateTime? FechaInicioMembresia { get; set; }

        public DateTime? FechaVencimientoMembresia { get; set; }
    }
}
