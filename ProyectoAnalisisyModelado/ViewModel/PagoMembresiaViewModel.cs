namespace ProyectoAnalisisyModelado.ViewModels;

public class PagoMembresiaViewModel
{
    public long MembresiaClienteId { get; set; }

    public int ClienteId { get; set; }

    public string NombreCliente { get; set; } = "";

    public string NombrePlan { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public string Estado { get; set; } = "";

    public decimal Precio { get; set; }

    public int DuracionDias { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public bool TieneMembresia { get; set; }

    public bool Aprobada { get; set; }

    public bool PuedePagar { get; set; }
}