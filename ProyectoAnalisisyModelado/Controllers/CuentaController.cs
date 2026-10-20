using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace ProyectoAnalisisyModelado.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public CuentaController(
        AppDbContext context,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(
            RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var correo = modelo.CorreoCliente.Trim();

            var usuarioExistente =
                await _userManager.FindByEmailAsync(correo);

            if (usuarioExistente != null)
            {
                ModelState.AddModelError(
                    nameof(modelo.CorreoCliente),
                    "Este correo ya está registrado.");

                return View(modelo);
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            IdentityUser? usuario = null;

            try
            {
                usuario = new IdentityUser
                {
                    UserName = correo,
                    Email = correo
                };

                var resultadoIdentity =
                    await _userManager.CreateAsync(
                        usuario,
                        modelo.Password);

                if (!resultadoIdentity.Succeeded)
                {
                    foreach (var error in resultadoIdentity.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error.Description);
                    }

                    return View(modelo);
                }

                // Todo registro público conserva el rol Cliente; nunca se acepta un rol desde el formulario.
                var resultadoRol = await _userManager.AddToRoleAsync(usuario, "Cliente");
                if (!resultadoRol.Succeeded)
                {
                    foreach (var error in resultadoRol.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    await _userManager.DeleteAsync(usuario);
                    return View(modelo);
                }

                var cliente = new Cliente
                {
                    IdUsuario = usuario.Id,
                    NombreCliente = modelo.NombreCliente.Trim(),
                    ApellidosCliente = modelo.ApellidosCliente.Trim(),
                    CorreoCliente = correo,
                    TelefonoCliente = modelo.TelefonoCliente,
                    FechaNacimientoCliente =
                        modelo.FechaNacimientoCliente,
                    GeneroCliente = modelo.GeneroCliente,
                    DireccionCliente = modelo.DireccionCliente,
                    CuentaActiva = true
                };

                _context.Clientes.Add(cliente);

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                // Iniciar sesión automáticamente
                await _signInManager.SignInAsync(
                    usuario,
                    isPersistent: false);

                // Mensaje para mostrar en el Dashboard
                TempData["MensajeRegistro"] =
                    $"¡Bienvenido/a, {cliente.NombreCliente}! Tu cuenta se creó correctamente.";

                // Ir al Dashboard del cliente
                return RedirectToAction("Index", "Cliente");
            }
            catch
            {
                await transaccion.RollbackAsync();

                if (usuario != null)
                {
                    await _userManager.DeleteAsync(usuario);
                }

                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo completar el registro. Inténtalo nuevamente.");

                return View(modelo);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel modelo,
            string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(modelo);

            var correo = modelo.Correo.Trim();

            var usuario = await _userManager.FindByEmailAsync(correo);

            if (usuario == null || string.IsNullOrEmpty(usuario.UserName))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo o contraseña incorrectos.");

                return View(modelo);
            }

            //// Comprobar que el usuario tenga un cliente asociado y activo
            //var cliente = await _context.Clientes
            //    .AsNoTracking()
            //    .FirstOrDefaultAsync(c => c.IdUsuario == usuario.Id);

            //if (cliente == null || !cliente.CuentaActiva)
            //{
            //    ModelState.AddModelError(
            //        string.Empty,
            //        "No se puede acceder con esta cuenta. Contacta con el administrador.");

            //    return View(modelo);
            //}

            //var resultado = await _signInManager.PasswordSignInAsync(
            //    usuario.UserName,
            //    modelo.Password,
            //    modelo.Recordarme,
            //    lockoutOnFailure: true);

            //if (resultado.Succeeded)
            //{
            //    if (!string.IsNullOrEmpty(returnUrl) &&
            //        Url.IsLocalUrl(returnUrl))
            //    {
            //        return Redirect(returnUrl);
            //    }

            //    return RedirectToAction("Index", "Cliente");
            //}

            //if (resultado.IsLockedOut)
            //{
            //    ModelState.AddModelError(
            //        string.Empty,
            //        "La cuenta está temporalmente bloqueada. Inténtalo más tarde.");
            //}
            //else
            //{
            //    ModelState.AddModelError(
            //        string.Empty,
            //        "Correo o contraseña incorrectos.");
            //}

            //return View(modelo); 

            // Los clientes deben tener su ficha activa; administrador e instructor no la necesitan.
            var esCliente = await _userManager.IsInRoleAsync(usuario, "Cliente");
            var esAdministrador = await _userManager.IsInRoleAsync(usuario, "Administrador");
            var esColaborador = await _userManager.IsInRoleAsync(usuario, "Colaborador");

            if (!esCliente && !esAdministrador && !esColaborador)
            {
                ModelState.AddModelError(string.Empty,
                    "Esta cuenta no tiene un rol asignado. Contacta con el administrador.");
                return View(modelo);
            }

            if (esCliente)
            {
                var cliente = await _context.Clientes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.IdUsuario == usuario.Id);

                if (cliente == null || !cliente.CuentaActiva)
                {
                    ModelState.AddModelError(string.Empty,
                        "No se puede acceder con esta cuenta. Contacta con el administrador.");
                    return View(modelo);
                }
            }

            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName,
                modelo.Password,
                modelo.Recordarme,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                if (esAdministrador)
                    return RedirectToAction("Index", "Admin");
                if (esColaborador)
                    return RedirectToAction("Index", "Colaborador");
                return RedirectToAction("Index", "Cliente");
            }

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La cuenta está temporalmente bloqueada. Inténtalo más tarde.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo o contraseña incorrectos.");
            }

            return View(modelo);
        }
    }
}