namespace ProyectoAnalisisyModelado.Models
{
    public class TipoMembresia
    {
        public int IdTipoMembresia { get; set; }

        public string NombreMembresia { get; set; } = string.Empty;

        public string? DescripcionMembresia { get; set; }

        public decimal Precio { get; set; }

        public short DuracionDias { get; set; }


        // relacion con ClienteMembresia
        public virtual ICollection<ClienteMembresia> ClienteMembresias { get; set; }
            = new List<ClienteMembresia>();
    }
}

