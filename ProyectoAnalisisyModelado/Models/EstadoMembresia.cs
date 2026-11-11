namespace ProyectoAnalisisyModelado.Models
{
    public class EstadoMembresia
    {
        public byte IdEstadoMembresia { get; set; }

        public string NombreEstado { get; set; } = string.Empty;


        // relacion con ClienteMembresia
        public virtual ICollection<ClienteMembresia> ClienteMembresias { get; set; }
            = new List<ClienteMembresia>();
    }
}
