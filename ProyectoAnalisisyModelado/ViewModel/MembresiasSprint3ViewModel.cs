using ProyectoAnalisisyModelado.Models;
namespace ProyectoAnalisisyModelado.ViewModels;
public class MembresiasSprint3ViewModel
{
    public List<TipoMembresia> Planes { get; set; } = new();
    public List<ClienteMembresia> Historial { get; set; } = new();
}
