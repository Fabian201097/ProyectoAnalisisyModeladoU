using Microsoft.AspNetCore.Mvc.Rendering;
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
        private readonly ILogger<CuentaController> _logger;

        public CuentaController(
            AppDbContext context,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<CuentaController> logger)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        private async Task CargarTiposIdentificacionAsync()
        {
            var tipos = await _context.Database
                .SqlQueryRaw<TipoIdentificacionOpcion>(
                    @"SELECT
                        CAST(TipoIdentificacionId AS int) AS Value,
                        Nombre AS Text
                      FROM dbo.TipoIdentificacion
                      WHERE Activo = 1")
                .ToListAsync();

            ViewBag.TiposIdentificacion = tipos.Select(t =>
                new SelectListItem(t.Text, t.Value.ToString()));
        }

        private sealed class TipoIdentificacionOpcion
        {
            public int Value { get; set; }
            public string Text { get; set; } = string.Empty;
        }

        // ==========================================
        // REGISTRO - GET
        // ==========================================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Registro()
        {
            await CargarTiposIdentificacionAsync();
            return View(new RegistroViewModel());
        }

        // ==========================================
        // REGISTRO - POST
        // ==========================================

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(
            RegistroViewModel modelo)
        {
            await CargarTiposIdentificacionAsync();

            if (!ModelState.IsValid)
                return View(modelo);

            var correo = modelo.CorreoCliente.Trim();
            var identificacion = modelo.NumeroIdentificacion.Trim();

            // Verificar identificación duplicada
            var identificacionExiste = await _context.Personas
                .AnyAsync(x =>
                    x.TipoIdentificacionId == modelo.TipoIdentificacionId &&
                    x.NumeroIdentificacion == identificacion);

            if (identificacionExiste)
            {
                ModelState.AddModelError(
                    nameof(modelo.NumeroIdentificacion),
                    "Esta identificación ya está registrada.");

                return View(modelo);
            }

            // Separar apellidos
            var apellidos = modelo.ApellidosCliente.Trim()
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            if (apellidos.Length == 0)
            {
                ModelState.AddModelError(
                    nameof(modelo.ApellidosCliente),
                    "Ingresá al menos un apellido.");

                return View(modelo);
            }

            // Verificar correo duplicado
            var usuarioExistente =
                await _userManager.FindByEmailAsync(correo);

            if (usuarioExistente != null)
            {
                ModelState.AddModelError(
                    nameof(modelo.CorreoCliente),
                    "Este correo ya está registrado.");

                return View(modelo);
            }

            IdentityUser? usuario = null;
            bool usuarioCreado = false;
            bool registroConfirmado = false;

            try
            {
                // Crear usuario de ASP.NET Identity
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

                usuarioCreado = true;

                // Todo registro público recibe únicamente el rol Cliente.
                // No aceptar roles provenientes del formulario.
                var resultadoRol = await _userManager.AddToRoleAsync(usuario, "Cliente");
                if (!resultadoRol.Succeeded)
                {
                    var erroresRol = string.Join("; ",
                        resultadoRol.Errors.Select(e => e.Description));
                    throw new InvalidOperationException(
                        $"No se pudo asignar el rol Cliente: {erroresRol}");
                }

                // Transacción para Persona y Cliente
                await using (var transaccion =
                    await _context.Database.BeginTransactionAsync())
                {
                    var persona = new Persona
                    {
                        UsuarioId = usuario.Id,
                        TipoIdentificacionId = modelo.TipoIdentificacionId,
                        NumeroIdentificacion = identificacion,
                        Nombre = modelo.NombreCliente.Trim(),
                        PrimerApellido = apellidos[0],
                        SegundoApellido = apellidos.Length > 1
                            ? apellidos[1]
                            : null,
                        FechaNacimiento = modelo.FechaNacimientoCliente,
                        Telefono = modelo.TelefonoCliente,
                        FechaCreacion = DateTime.UtcNow,
                        Activo = true
                    };

                    _context.Personas.Add(persona);
                    await _context.SaveChangesAsync();

                    var cliente = new Cliente
                    {
                        IdCliente = persona.PersonaId,
                        CuentaActiva = true
                    };

                    _context.Clientes.Add(cliente);

                    _context.Entry(cliente)
                        .Property("FechaRegistro")
                        .CurrentValue = DateTime.UtcNow.Date;

                    await _context.SaveChangesAsync();

                    // Confirmar ambas inserciones
                    await transaccion.CommitAsync();
                }

                registroConfirmado = true;

                _logger.LogInformation(
                    "Registro completado para el usuario {UserId}",
                    usuario.Id);

                // Iniciar sesión automáticamente
                await _signInManager.SignInAsync(
                    usuario,
                    isPersistent: false);

                TempData["MensajeRegistro"] =
                    $"¡Bienvenido/a, {modelo.NombreCliente.Trim()}! " +
                    "Tu cuenta se creó correctamente.";

                return RedirectToAction("Index", "Cliente");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al registrar el usuario.");

                // Eliminar el usuario Identity solamente
                // si la información del cliente no se guardó.
                if (usuarioCreado &&
                    !registroConfirmado &&
                    usuario != null)
                {
                    try
                    {
                        var resultadoEliminar =
                            await _userManager.DeleteAsync(usuario);

                        if (!resultadoEliminar.Succeeded)
                        {
                            _logger.LogWarning(
                                "No se pudo limpiar el usuario Identity {UserId}",
                                usuario.Id);
                        }
                    }
                    catch (Exception errorEliminar)
                    {
                        _logger.LogError(
                            errorEliminar,
                            "Error al limpiar el usuario Identity.");
                    }
                }

                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo completar el registro. Inténtalo nuevamente.");

                return View(modelo);
            }
        }

        // ==========================================
        // LOGIN - GET
        // ==========================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // ==========================================
        // LOGIN - POST
        // ==========================================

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

            var usuario =
                await _userManager.FindByEmailAsync(correo);

            if (usuario == null ||
                string.IsNullOrEmpty(usuario.UserName))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo o contraseña incorrectos.");

                return View(modelo);
            }

            // Personal administrativo: su autorización depende del rol de Identity.
            // Los clientes siguen necesitando Persona y Cliente activos.
            var esAdministrador = await _userManager.IsInRoleAsync(usuario, "Administrador");
            var esColaborador = await _userManager.IsInRoleAsync(usuario, "Colaborador");

            if (!esAdministrador && !esColaborador)
            {
                // Compatibilidad con clientes existentes en Azure SQL.
                var persona = await _context.Personas
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.UsuarioId == usuario.Id);

                var cliente = persona == null
                    ? null
                    : await _context.Clientes
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.IdCliente == persona.PersonaId);

                if (persona == null || !persona.Activo ||
                    cliente == null || !cliente.CuentaActiva)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "No se puede acceder con esta cuenta. " +
                        "Contacta con el administrador.");

                    return View(modelo);
                }
            }

            // Validar las credenciales con ASP.NET Identity
            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName,
                modelo.Password,
                modelo.Recordarme,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                // Los clientes antiguos no tenían rol; asignarlo únicamente
                // después de validar contraseña y su ficha activa en la BD.
                if (!esAdministrador && !esColaborador &&
                    !await _userManager.IsInRoleAsync(usuario, "Cliente"))
                {
                    var asignacion = await _userManager.AddToRoleAsync(usuario, "Cliente");
                    if (!asignacion.Succeeded)
                    {
                        await _signInManager.SignOutAsync();
                        _logger.LogWarning(
                            "No se pudo asignar el rol Cliente a {UserId}", usuario.Id);
                        ModelState.AddModelError(
                            string.Empty,
                            "No se pudo completar el acceso. Inténtalo nuevamente.");
                        return View(modelo);
                    }

                    // Renovar la sesión para incluir el rol recién asignado.
                    await _signInManager.RefreshSignInAsync(usuario);
                }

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

            if (resultado.IsNotAllowed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "El inicio de sesión no está permitido. " +
                    "Revisá la configuración de la cuenta.");

                return View(modelo);
            }

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La cuenta está temporalmente bloqueada. " +
                    "Inténtalo más tarde.");

                return View(modelo);
            }

            if (resultado.RequiresTwoFactor)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La cuenta requiere verificación adicional.");

                return View(modelo);
            }

            ModelState.AddModelError(
                string.Empty,
                "Correo o contraseña incorrectos.");

            return View(modelo);
        }
    }
}
