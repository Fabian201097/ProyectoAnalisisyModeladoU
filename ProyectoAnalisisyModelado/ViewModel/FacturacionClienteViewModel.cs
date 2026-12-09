namespace ProyectoAnalisisyModelado.ViewModels;

public class FacturacionClienteViewModel
{
    public string NombreCliente { get; set; } = "";

    public string MembresiaActual { get; set; } = "";

    public DateTime? FechaVencimiento { get; set; }

    public List<FacturaClienteViewModel> Facturas { get; set; } = new();

    public decimal TotalPagado =>
        Facturas.Sum(f => f.MontoPagado);

    public int TotalFacturas =>
        Facturas.Count(f => f.Estado == "EMITIDA");

    public DateTime? FechaUltimoPago { get; set; }

    public string UltimoMetodoPago { get; set; } = "";
}

public class FacturaClienteViewModel
{
    public long FacturaId { get; set; }

    public long NumeroFactura { get; set; }

    public DateTime FechaEmision { get; set; }

    public string Concepto { get; set; } = "";

    public decimal Monto { get; set; }

    public decimal MontoPagado { get; set; }

    public string Estado { get; set; } = "";

    public bool Pagada =>
        Estado == "EMITIDA" &&
        Monto > 0 &&
        MontoPagado >= Monto;
}