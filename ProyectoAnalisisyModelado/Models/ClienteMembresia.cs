namespace ProyectoAnalisisyModelado.Models
{
    public class ClienteMembresia
    {
        public long IdClienteMembresia { get; set; }


        // llaves Foraneas
        public int IdCliente { get; set; }

        public int IdTipoMembresia { get; set; }

        public byte IdEstadoMembresia { get; set; }


        public decimal PrecioAplicado { get; set; }

        // fechas inicio y vencimiento
        public DateTime FechaInicio { get; set; }

        public DateTime FechaVencimiento { get; set; }


        // relaciones
        public virtual Cliente Cliente { get; set; } = null!;

        public virtual TipoMembresia TipoMembresia { get; set; } = null!;

        public virtual EstadoMembresia EstadoMembresia { get; set; } = null!;
    }
}
