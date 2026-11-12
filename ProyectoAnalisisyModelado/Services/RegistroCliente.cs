using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;

namespace ProyectoAnalisisyModelado.Services;

internal static class RegistroCliente
{
	// El llamador controla la transacción que contiene ambas inserciones.
	internal static async Task GuardarAsync(AppDbContext db, Persona persona)
	{
		db.Personas.Add(persona);
		await db.SaveChangesAsync();

		var cliente = new Cliente { IdCliente = persona.PersonaId, CuentaActiva = true };
		db.Clientes.Add(cliente);
		db.Entry(cliente).Property<DateTime>("FechaRegistro").CurrentValue = DateTime.UtcNow.Date;
		await db.SaveChangesAsync();
	}
}
