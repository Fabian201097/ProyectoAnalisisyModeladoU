using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class AdminController
{
	[HttpGet]
	public Task<IActionResult> RegistrarUsuario()
		=> MostrarRegistroUsuarioAsync(new RegistroUsuarioAdminViewModel());

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> RegistrarUsuario(
		RegistroUsuarioAdminViewModel modelo, [FromServices] ILogger<AdminController> logger)
	{
		bool esCliente = modelo.Rol == "Cliente";
		if (!esCliente && modelo.Rol != "Administrador")
			ModelState.AddModelError(nameof(modelo.Rol), "Seleccioná Cliente o Administrador.");

		if (esCliente)
		{
			if (modelo.TipoIdentificacionId is null or 0)
				ModelState.AddModelError(nameof(modelo.TipoIdentificacionId), "Seleccioná un tipo de identificación.");
			if (string.IsNullOrWhiteSpace(modelo.NumeroIdentificacion))
				ModelState.AddModelError(nameof(modelo.NumeroIdentificacion), "Ingresá la identificación.");
			if (modelo.FechaNacimiento?.Date > DateTime.Today)
				ModelState.AddModelError(nameof(modelo.FechaNacimiento), "La fecha no puede ser futura.");
		}

		if (!ModelState.IsValid)
			return await MostrarRegistroUsuarioAsync(modelo);

		try
		{
			if (await GuardarUsuarioManualAsync(modelo, esCliente))
			{
				TempData["UsuarioActualizado"] = "La cuenta se registró correctamente.";
				return RedirectToAction(nameof(Usuarios));
			}
		}
		catch (Exception ex) when (ex is DbUpdateException or SqlException)
		{
			logger.LogError(ex, "Error al registrar manualmente una cuenta.");
			ModelState.AddModelError(string.Empty, "No se pudo guardar la cuenta. Revisá los datos e intentá de nuevo.");
		}

		return await MostrarRegistroUsuarioAsync(modelo);
	}

	private async Task<bool> GuardarUsuarioManualAsync(RegistroUsuarioAdminViewModel modelo, bool esCliente)
	{
		var correo = modelo.Correo.Trim();
		var usuario = new IdentityUser
		{
			UserName = correo,
			Email = correo,
			PhoneNumber = modelo.Telefono?.Trim(),
			EmailConfirmed = true
		};

		// Identity y los datos del cliente comparten la misma base y transacción.
		await using var transaccion = await _identityContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
		if (await _userManager.FindByEmailAsync(correo) != null)
		{
			ModelState.AddModelError(nameof(modelo.Correo), "Este correo ya está registrado.");
			return false;
		}

		await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
			.UseSqlServer(_identityContext.Database.GetDbConnection()).Options);
		await db.Database.UseTransactionAsync(transaccion.GetDbTransaction());

		if (esCliente)
		{
			var tipoId = modelo.TipoIdentificacionId!.Value;
			if (!await db.Database.SqlQuery<int>($"""
                SELECT CAST(TipoIdentificacionId AS int) AS [Value]
                FROM dbo.TipoIdentificacion WHERE Activo = 1 AND TipoIdentificacionId = {tipoId}
                """).AnyAsync())
			{
				ModelState.AddModelError(nameof(modelo.TipoIdentificacionId), "Seleccioná un tipo de identificación activo.");
				return false;
			}

			var identificacion = modelo.NumeroIdentificacion!.Trim();
			if (await db.Personas.AnyAsync(p => p.TipoIdentificacionId == tipoId && p.NumeroIdentificacion == identificacion))
			{
				ModelState.AddModelError(nameof(modelo.NumeroIdentificacion), "Esta identificación ya está registrada.");
				return false;
			}
		}

		if (!ValidarResultadoIdentity(await _userManager.CreateAsync(usuario, modelo.Password)) ||
			!ValidarResultadoIdentity(await _userManager.AddToRoleAsync(usuario, modelo.Rol)))
			return false;

		var nombre = modelo.Nombre.Trim();
		var primerApellido = modelo.PrimerApellido.Trim();
		var segundoApellido = modelo.SegundoApellido?.Trim();

		if (esCliente)
		{
			await RegistroCliente.GuardarAsync(db, new Persona
			{
				UsuarioId = usuario.Id,
				TipoIdentificacionId = modelo.TipoIdentificacionId!.Value,
				NumeroIdentificacion = modelo.NumeroIdentificacion!.Trim(),
				Nombre = nombre,
				PrimerApellido = primerApellido,
				SegundoApellido = segundoApellido,
				FechaNacimiento = modelo.FechaNacimiento?.Date,
				Telefono = usuario.PhoneNumber,
				FechaCreacion = DateTime.UtcNow,
				Activo = true
			});
		}
		else
		{
			var nombreCompleto = string.Join(" ", new[] { nombre, primerApellido, segundoApellido }
				.Where(parte => !string.IsNullOrWhiteSpace(parte)));
			if (!ValidarResultadoIdentity(await _userManager.AddClaimAsync(usuario, new Claim("NombreCompleto", nombreCompleto))))
				return false;
		}

		await transaccion.CommitAsync();
		return true;
	}

	private bool ValidarResultadoIdentity(IdentityResult resultado)
	{
		foreach (var error in resultado.Errors)
			ModelState.AddModelError(string.Empty, error.Description);
		return resultado.Succeeded;
	}

	private async Task<IActionResult> MostrarRegistroUsuarioAsync(RegistroUsuarioAdminViewModel modelo)
	{
		var catalogo = await _context.Database.SqlQueryRaw<TipoIdentificacionRegistro>(
			"SELECT CAST(TipoIdentificacionId AS int) AS Id, Nombre FROM dbo.TipoIdentificacion WHERE Activo = 1 ORDER BY Nombre")
			.ToListAsync();
		modelo.TiposIdentificacion = catalogo.Select(tipo => new SelectListItem(tipo.Nombre, tipo.Id.ToString())).ToList();
		return View(nameof(RegistrarUsuario), modelo);
	}

	private sealed class TipoIdentificacionRegistro
	{
		public int Id { get; set; }
		public string Nombre { get; set; } = "";
	}
}
