using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
	public partial class CuentaController
	{
		private const string MensajeEnlaceInvalido = "El enlace no es válido o ya venció. Solicitá uno nuevo.";

		// ==========================================
		// SCRUM-9 - RECUPERAR CONTRASEÑA (paso 1: pedir el enlace)
		// ==========================================

		[AllowAnonymous]
		[HttpGet]
		public IActionResult RecuperarPassword() => View(new RecuperarPasswordViewModel());

		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> RecuperarPassword(RecuperarPasswordViewModel modelo)
		{
			if (!ModelState.IsValid)
				return View(modelo);

			var usuario = await _userManager.FindByEmailAsync(modelo.Correo.Trim());

			if (usuario != null && await EsCuentaClienteAsync(usuario))
			{
				try
				{
					var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);

					// El token puede traer caracteres que no sirven en una URL: se codifica en Base64Url.
					var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
					var enlace = Url.Action(
						nameof(RestablecerPassword), "Cuenta",
						new { correo = usuario.Email, token = tokenCodificado },
						Request.Scheme);

					var enlaceHtml = HtmlEncoder.Default.Encode(enlace ?? string.Empty);
					var cuerpo =
						"<p>Hola,</p>" +
						"<p>Recibimos una solicitud para restablecer la contraseña de tu cuenta de Wellness Hub.</p>" +
						$"<p><a href=\"{enlaceHtml}\">Restablecer mi contraseña</a></p>" +
						"<p>El enlace vence en 1 hora. Si no fuiste vos, ignorá este correo: tu contraseña no cambiará.</p>";

					await _correo.EnviarAsync(usuario.Email!, "Restablecer tu contraseña - Wellness Hub", cuerpo);
				}
				catch (Exception ex)
				{
					// Si falla el envío no se le dice al usuario: la respuesta debe ser igual exista o no la cuenta.
					_logger.LogError(ex, "No se pudo enviar el correo de recuperación al usuario {UserId}", usuario.Id);
				}
			}

			// Mismo mensaje siempre: no se revela qué correos están registrados.
			return RedirectToAction(nameof(RecuperarPasswordConfirmacion));
		}

		[AllowAnonymous]
		[HttpGet]
		public IActionResult RecuperarPasswordConfirmacion() => View();

		// ==========================================
		// SCRUM-9 - RECUPERAR CONTRASEÑA (paso 2: nueva contraseña)
		// ==========================================

		[AllowAnonymous]
		[HttpGet]
		public IActionResult RestablecerPassword(string? correo, string? token)
		{
			if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(token))
			{
				_logger.LogWarning("RestablecerPassword: el enlace llegó sin correo o sin token.");
				TempData["RecuperarError"] = MensajeEnlaceInvalido;
				return RedirectToAction(nameof(RecuperarPassword));
			}

			return View(new RestablecerPasswordViewModel { Correo = correo, Token = token });
		}

		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> RestablecerPassword(RestablecerPasswordViewModel modelo)
		{
			if (!ModelState.IsValid)
				return View(modelo);

			var usuario = await _userManager.FindByEmailAsync(modelo.Correo.Trim());
			if (usuario == null || !await EsCuentaClienteAsync(usuario))
			{
				_logger.LogWarning("RestablecerPassword: la cuenta no existe o no es de cliente.");
				// Mismo mensaje que un token vencido: no se confirma si la cuenta existe.
				ModelState.AddModelError(string.Empty, MensajeEnlaceInvalido);
				return View(modelo);
			}

			string token;
			try
			{
				token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(modelo.Token));
			}
			catch (FormatException)
			{
				_logger.LogWarning("RestablecerPassword: el token no tiene un formato válido (enlace copiado incompleto o con texto extra).");
				ModelState.AddModelError(string.Empty, MensajeEnlaceInvalido);
				return View(modelo);
			}

			// Identity valida el token (firma, usuario y vencimiento) y las reglas de contraseña,
			// y al cambiarla renueva el SecurityStamp: cierra las sesiones abiertas con la clave anterior.
			var resultado = await _userManager.ResetPasswordAsync(usuario, token, modelo.Password);
			if (!resultado.Succeeded)
			{
				_logger.LogWarning("RestablecerPassword rechazado para {UserId}: {Codigos}",
					usuario.Id, string.Join(", ", resultado.Errors.Select(e => e.Code)));

				foreach (var error in resultado.Errors)
				{
					ModelState.AddModelError(string.Empty,
						error.Code == nameof(IdentityErrorDescriber.InvalidToken)
							? MensajeEnlaceInvalido
							: error.Description);
				}

				return View(modelo);
			}

			// Quien demuestra ser dueño del correo también recupera el acceso si estaba bloqueada por intentos fallidos.
			await _userManager.SetLockoutEndDateAsync(usuario, null);
			await _userManager.ResetAccessFailedCountAsync(usuario);

			_logger.LogInformation("Contraseña restablecida para el usuario {UserId}", usuario.Id);

			TempData["MensajeLogin"] = "Tu contraseña se actualizó. Iniciá sesión con la nueva contraseña.";
			return RedirectToAction(nameof(Login));
		}

		// Misma regla que Login: es cliente toda cuenta que no sea Administrador ni Colaborador
		// (los clientes antiguos pueden no tener el rol "Cliente" asignado todavía).
		private async Task<bool> EsCuentaClienteAsync(IdentityUser usuario) =>
			!await _userManager.IsInRoleAsync(usuario, "Administrador") &&
			!await _userManager.IsInRoleAsync(usuario, "Colaborador");

		// ==========================================
		// SCRUM-10 - MI SESIÓN
		// ==========================================

		[Authorize]
		[HttpGet]
		public async Task<IActionResult> Sesiones()
		{
			var usuario = await _userManager.GetUserAsync(User);
			if (usuario == null) return Challenge();

			// Las propiedades de la cookie guardan cuándo se emitió y cuándo vence esta sesión.
			var autenticacion = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
			var roles = await _userManager.GetRolesAsync(usuario);

			return View(new MiSesionViewModel
			{
				Correo = usuario.Email ?? usuario.UserName ?? string.Empty,
				Roles = roles.Count == 0 ? "Sin rol" : string.Join(", ", roles),
				InicioSesion = autenticacion.Properties?.IssuedUtc?.LocalDateTime,
				ExpiraSesion = autenticacion.Properties?.ExpiresUtc?.LocalDateTime,
				Persistente = autenticacion.Properties?.IsPersistent ?? false
			});
		}

		// Cierra la sesión de ESTE dispositivo (reemplaza al enlace que solo volvía a Home).
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CerrarSesion()
		{
			await _signInManager.SignOutAsync();
			return RedirectToAction("Index", "Home");
		}

		// Cierra TODAS las sesiones menos la actual: renueva el SecurityStamp (invalida las cookies
		// de los demás dispositivos) y vuelve a emitir la cookie de este dispositivo con el valor nuevo.
		[Authorize]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CerrarOtrasSesiones()
		{
			var usuario = await _userManager.GetUserAsync(User);
			if (usuario == null) return Challenge();

			var resultado = await _userManager.UpdateSecurityStampAsync(usuario);
			if (!resultado.Succeeded)
			{
				TempData["SesionError"] = "No se pudieron cerrar las otras sesiones. Inténtalo nuevamente.";
				return RedirectToAction(nameof(Sesiones));
			}

			await _signInManager.RefreshSignInAsync(usuario);

			TempData["SesionOk"] = "Se cerraron las sesiones abiertas en tus otros dispositivos.";
			return RedirectToAction(nameof(Sesiones));
		}
	}
}