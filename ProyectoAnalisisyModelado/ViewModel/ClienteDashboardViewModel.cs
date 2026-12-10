namespace ProyectoAnalisisyModelado.ViewModel;

public class ClienteDashboardViewModel
{
    public string NombreCliente { get; set; } = "Cliente";
    public string? NombreMembresia { get; set; }
    public string? EstadoMembresia { get; set; }
    public DateTime? FechaVencimientoMembresia { get; set; }
    public int InscripcionesMes { get; set; }
    public int ProximasActividadesCount { get; set; }
    public int RegistrosProgreso { get; set; }
    public List<ActividadDashboardViewModel> ProximasActividades { get; set; } = new();
}

public class ActividadDashboardViewModel
{
    public string Nombre { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Estado { get; set; } = string.Empty;
}