namespace ProyectoAnalisisyModelado.ViewModels;

public class FacturacionAdminViewModel
{
    public List<FacturaAdminViewModel> Facturas { get; set; } = new();

    public int FacturasEmitidas =>
        Facturas.Count(f => f.Estado == "EMITIDA");

    public decimal TotalFacturado =>
        Facturas.Where(f => f.Estado == "EMITIDA")
                .Sum(f => f.Monto);

    public int FacturasPagadas =>
        Facturas.Count(f => f.Pagada);

    public int FacturasPendientes =>
        Facturas.Count(f => f.Estado == "EMITIDA" && !f.Pagada);
}

public class FacturaAdminViewModel
{
    public long FacturaId { get; set; }

    public long NumeroFactura { get; set; }

    public int ClienteId { get; set; }

    public string Cliente { get; set; } = "";

    public string Concepto { get; set; } = "";

    public DateTime FechaEmision { get; set; }

    public decimal Monto { get; set; }

    public decimal MontoPagado { get; set; }

    public string Estado { get; set; } = "";

    public bool Pagada =>
        Estado == "EMITIDA" &&
        Monto > 0 &&
        MontoPagado >= Monto;

    public string EstadoMostrar => Estado switch
    {
        "ANULADA" => "Anulada",
        "BORRADOR" => "Borrador",
        "EMITIDA" => Pagada ? "Pagada" : "Pendiente",
        _ => Estado
    };
}