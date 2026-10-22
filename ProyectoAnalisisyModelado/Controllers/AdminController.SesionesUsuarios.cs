using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
	public partial class AdminController
	{
		// ============================================
		// SCRUM-10 - Sesiones de usuarios (vista del administrador)
		// ============================================
		[HttpGet]
		public async Task<IActionResult> SesionesUsuarios(string? buscar)
		{
			buscar = buscar?.Trim();
			var usuarioActualId = _userManager.GetUserId(User);

			var cuentas = await _userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();

			// Roles, nombres de personal (claim) y nombres de clientes (Persona) en consultas únicas.
			var roles = await (from ur in _identityContext.UserRoles.AsNoTracking()
							   join r in _identityContext.Roles.AsNoTracking() on ur.RoleId equals r.Id
							   select new { ur.UserId, r.Name }).ToListAsync();
			var rolesPorUsuario = roles
				.GroupBy(r => r.UserId)
				.ToDictionary(g => g.Key, g => string.Join(", ", g.Select(r => r.Name)));

			var nombresPersonal = await _identityContext.UserClaims.AsNoTracking()
				.Where(c => c.ClaimType == "NombreCompleto")
				.ToListAsync();
			var nombrePorUsuario = nombresPersonal
				.GroupBy(c => c.UserId)
				.ToDictionary(g => g.Key, g => g.First().ClaimValue ?? "");

			var personas = await _context.Personas.AsNoTracking()
				.Where(p => p.UsuarioId != null)
				.Select(p => new { p.UsuarioId, p.Nombre, p.PrimerApellido, p.SegundoApellido })
				.ToListAsync();
			foreach (var persona in personas)
			{
				nombrePorUsuario.TryAdd(persona.UsuarioId!,
					UnirNombre(persona.Nombre, persona.PrimerApellido, persona.SegundoApellido));
			}

			var ahora = DateTimeOffset.UtcNow;
			var modelo = new SesionesUsuariosViewModel { Buscar = buscar };

			foreach (var cuenta in cuentas)
			{
				var item = new SesionUsuarioViewModel
				{
					UsuarioId = cuenta.Id,
					Correo = cuenta.Email ?? cuenta.UserName ?? "Sin correo",
					Nombre = nombrePorUsuario.GetValueOrDefault(cuenta.Id, "Sin nombre registrado"),
					Roles = rolesPorUsuario.GetValueOrDefault(cuenta.Id, "Sin rol"),
					Bloqueada = cuenta.LockoutEnd.HasValue && cuenta.LockoutEnd.Value > ahora,
					EsCuentaActual = cuenta.Id == usuarioActualId
				};

				if (string.IsNullOrWhiteSpace(buscar) ||
					item.Correo.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
					item.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase))
					modelo.Usuarios.Add(item);
			}

			return View(modelo);
		}

		// Cambiar el SecurityStamp invalida todas las cookies de sesión de ese usuario:
		// en su próxima petición Identity detecta que no coincide y lo envía a iniciar sesión.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CerrarSesionesUsuario(string id, string? buscar)
		{
			if (string.IsNullOrWhiteSpace(id)) return BadRequest();

			var usuario = await _userManager.FindByIdAsync(id);
			if (usuario == null) return NotFound();

			// Para la cuenta propia existe "Mi sesión" (Cuenta/Sesiones), que conserva la sesión actual.
			if (usuario.Id == _userManager.GetUserId(User))
			{
				TempData["SesionesError"] = "Para tu propia cuenta usá la opción \"Mi sesión\" del menú.";
				return RedirectToAction(nameof(SesionesUsuarios), new { buscar });
			}

			var resultado = await _userManager.UpdateSecurityStampAsync(usuario);
			if (!resultado.Succeeded)
			{
				TempData["SesionesError"] = "No se pudieron cerrar las sesiones del usuario. Inténtalo nuevamente.";
				return RedirectToAction(nameof(SesionesUsuarios), new { buscar });
			}

			TempData["SesionesOk"] = $"Se cerraron las sesiones abiertas de {usuario.Email ?? usuario.UserName}.";
			return RedirectToAction(nameof(SesionesUsuarios), new { buscar });
		}
	}
}
