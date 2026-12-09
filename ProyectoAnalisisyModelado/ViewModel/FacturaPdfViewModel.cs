namespace ProyectoAnalisisyModelado.ViewModels;

public class FacturaPdfViewModel
{
    public long FacturaId { get; set; }

    public long NumeroFactura { get; set; }

    public int ClienteId { get; set; }

    public string NombreCliente { get; set; } = "";

    public DateTime FechaEmision { get; set; }

    public string Estado { get; set; } = "";

    public string MetodoPago { get; set; } = "";

    public string ReferenciaPago { get; set; } = "";

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public List<DetalleFacturaPdfViewModel> Detalles { get; set; } = new();

    public decimal Subtotal =>
        Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

    public decimal Descuento =>
        Detalles.Sum(d => d.Descuento);

    public decimal Impuesto =>
        Detalles.Sum(d => d.Impuesto);

    public decimal Total =>
        Detalles.Sum(d => d.Total);

    public decimal MontoPagado { get; set; }

    public bool Pagada =>
        Estado == "EMITIDA" &&
        Total > 0 &&
        MontoPagado >= Total;
}

public class DetalleFacturaPdfViewModel
{
    public string Descripcion { get; set; } = "";

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }
}