namespace ProyectoAnalisisyModelado.ViewModels;

public class ReportesOperativosViewModel
{
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public int TotalClientes { get; set; }
    public int ClientesNuevos { get; set; }
    public int MembresiasActivas { get; set; }
    public int MembresiasVencidas { get; set; }
    public int MembresiasPendientes { get; set; }
    public decimal IngresosConfirmados { get; set; }
    public int PagosConfirmados { get; set; }
    public int Inscripciones { get; set; }
    public int ConsultasRecibidas { get; set; }
    public int ConsultasPendientes { get; set; }
    public int Citas { get; set; }
    public int EvaluacionesFisicas { get; set; }
    public List<ReporteMensualViewModel> IngresosPorMes { get; set; } = new();
}

public class ReporteMensualViewModel
{
    public string Mes { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
