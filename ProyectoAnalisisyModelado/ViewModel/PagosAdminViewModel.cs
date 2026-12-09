namespace ProyectoAnalisisyModelado.ViewModels;

public class PagosAdminViewModel
{
    public List<PagoAdminViewModel> Pagos { get; set; } = new();

    public List<MembresiaPendientePagoViewModel> MembresiasPendientes
    { get; set; } = new();

    public int TotalPagos => Pagos.Count;

    public int PagosConfirmados =>
        Pagos.Count(p => p.Estado == "CONFIRMADO");

    public int PagosRechazados =>
        Pagos.Count(p => p.Estado == "RECHAZADO");

    public decimal IngresosConfirmados =>
        Pagos.Where(p => p.Estado == "CONFIRMADO")
             .Sum(p => p.Monto);
}

public class PagoAdminViewModel
{
    public long PagoId { get; set; }

    public int ClienteId { get; set; }

    public string Cliente { get; set; } = "";

    public string Concepto { get; set; } = "";

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string MetodoPago { get; set; } = "";

    public string Estado { get; set; } = "";

    public string Referencia { get; set; } = "";

    public string Observacion { get; set; } = "";
}
public class MembresiaPendientePagoViewModel
{
    public long MembresiaClienteId { get; set; }

    public int ClienteId { get; set; }

    public string Cliente { get; set; } = "";

    public string NombrePlan { get; set; } = "";

    public decimal Monto { get; set; }
}