namespace ProyectoAnalisisyModelado.ViewModels;
public class CitasClienteSprint3ViewModel
{
    public List<CitaFilaSprint3> Citas { get; set; } = new();
    public List<ProyectoAnalisisyModelado.Models.Servicio> Servicios { get; set; } = new();
    public List<ColaboradorOpcionSprint3> Colaboradores { get; set; } = new();
    public List<ServicioColaboradorSprint3> Asignaciones { get; set; } = new();
}
public class CitaFilaSprint3
{
    public long Id { get; set; }
    public string Servicio { get; set; } = "";
    public string Colaborador { get; set; } = "";
    public string Estado { get; set; } = "";
    public bool Cancelable { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
}
public class ColaboradorOpcionSprint3
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class ServicioColaboradorSprint3
{
    public int ServicioId { get; set; }
    public int ColaboradorId { get; set; }
}
