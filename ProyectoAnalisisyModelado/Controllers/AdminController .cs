using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using System.Security.Claims;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IdentityAppDbContext _identityContext;

        public AdminController(
            UserManager<IdentityUser> userManager,
            AppDbContext context,
            IdentityAppDbContext identityContext)
        {
            _userManager = userManager;
            _context = context;
            _identityContext = identityContext;
        }

        public IActionResult Index()
        {

            return View();

        }
        public IActionResult Consultas()
        {
            return View();
        }
        public IActionResult Promociones()
        {
            return View();
        }
        public IActionResult Biblioteca()
        {
            return View();
        }

        public IActionResult Perfil()
        {
            return View();
        }
        public IActionResult Membresia()
        {
            return View();
        }
        public IActionResult Pagos()
        {
            return View();
        }
        public IActionResult Facturacion()
        {
            return View();
        }
        public IActionResult Citas()
        {
            return View();
        }
        public IActionResult Entrenamiento()
        {
            return View();
        }
        public IActionResult Nutricion()
        {
            return View();
        }
        public IActionResult Progreso()
        {
            return View();
        }
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult Horarios()
        {
            return View();
        }
        public IActionResult Actividades()
        {
            return View();
        }
        public IActionResult Inventario()
        {
            return View();
        }
        public IActionResult Notificaciones()
        {
            return View();
        }
        // La lista corresponde a usuarios reales en la base de datos, no datos de ejemplo.
        private async Task<IActionResult> MostrarColaboradoresAsync(CrearColaboradorViewModel modelo)
        {
            var colaboradores = await _userManager.GetUsersInRoleAsync("Colaborador");
            var nombres = new Dictionary<string, string>();
            foreach (var colaborador in colaboradores)
            {
                var claims = await _userManager.GetClaimsAsync(colaborador);
                nombres[colaborador.Id] = claims
                    .FirstOrDefault(c => c.Type == "NombreCompleto")?.Value ?? "Sin nombre registrado";
            }

            ViewBag.Colaboradores = colaboradores;
            ViewBag.NombresColaboradores = nombres;
            return View("Colaboradores", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Colaboradores()
        {
            return await MostrarColaboradoresAsync(new CrearColaboradorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearColaborador(CrearColaboradorViewModel modelo)
        {
            if (!ModelState.IsValid)
                return await MostrarColaboradoresAsync(modelo);

            var correo = modelo.Correo.Trim();
            var existente = await _userManager.FindByEmailAsync(correo);
            if (existente != null)
            {
                ModelState.AddModelError(nameof(modelo.Correo), "Ya existe una cuenta con ese correo.");
                return await MostrarColaboradoresAsync(modelo);
            }

            var usuario = new IdentityUser
            {
                UserName = correo,
                Email = correo,
                PhoneNumber = string.IsNullOrWhiteSpace(modelo.Telefono) ? null : modelo.Telefono.Trim(),
                EmailConfirmed = true
            };

            var resultadoCrear = await _userManager.CreateAsync(usuario, modelo.Password);
            if (!resultadoCrear.Succeeded)
            {
                foreach (var error in resultadoCrear.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            var resultadoRol = await _userManager.AddToRoleAsync(usuario, "Colaborador");
            if (!resultadoRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);
                foreach (var error in resultadoRol.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            // Guardamos el nombre como claim de Identity, sin modificar el esquema de negocio existente.
            var resultadoClaim = await _userManager.AddClaimAsync(
                usuario,
                new System.Security.Claims.Claim(
                    "NombreCompleto",
                    $"{modelo.Nombre.Trim()} {modelo.Apellidos.Trim()}"));

            if (!resultadoClaim.Succeeded)
            {
                await _userManager.RemoveFromRoleAsync(usuario, "Colaborador");
                await _userManager.DeleteAsync(usuario);
                foreach (var error in resultadoClaim.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            TempData["MensajeColaborador"] = $"La cuenta de colaborador para {modelo.Nombre.Trim()} {modelo.Apellidos.Trim()} se creó correctamente.";
            return RedirectToAction(nameof(Colaboradores));
        }
        // ============================================
        // SCRUM-48 - Visualizar perfiles de usuarios
        // ============================================
        [HttpGet]
        public async Task<IActionResult> Usuarios(string? buscar)
        {
            // Identity es la fuente de todas las cuentas; Persona es la fuente
            // de los datos personales de los clientes en WellnessHub_Dev.
            var cuentas = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();
            var personas = await _context.Personas.AsNoTracking().ToListAsync();
            var clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            var personasPorUsuario = personas
                .Where(p => !string.IsNullOrEmpty(p.UsuarioId))
                .GroupBy(p => p.UsuarioId!)
                .ToDictionary(g => g.Key, g => g.First());
            var clientesPorPersona = clientes.ToDictionary(c => c.IdCliente);

            var modelo = new UsuariosAdminViewModel { Buscar = buscar?.Trim() };
            foreach (var cuenta in cuentas)
            {
                var roles = await _userManager.GetRolesAsync(cuenta);
                var esCliente = roles.Contains("Cliente");
                personasPorUsuario.TryGetValue(cuenta.Id, out var persona);

                string nombre;
                string? telefono;
                string estado;
                if (esCliente)
                {
                    nombre = persona == null ? "Sin perfil personal" :
                        string.Join(" ", new[] { persona.Nombre, persona.PrimerApellido, persona.SegundoApellido }
                            .Where(x => !string.IsNullOrWhiteSpace(x)));
                    telefono = persona?.Telefono;
                    estado = persona != null && persona.Activo &&
                        clientesPorPersona.TryGetValue(persona.PersonaId, out var cliente) && cliente.CuentaActiva
                            ? "Activo" : "Inactivo / sin datos";
                }
                else
                {
                    var claims = await _userManager.GetClaimsAsync(cuenta);
                    nombre = claims.FirstOrDefault(c => c.Type == "NombreCompleto")?.Value
                        ?? "Sin nombre registrado";
                    telefono = cuenta.PhoneNumber;
                    estado = "Registrado";
                }

                var item = new UsuarioListadoViewModel
                {
                    UsuarioId = cuenta.Id,
                    Correo = cuenta.Email ?? cuenta.UserName ?? "Sin correo",
                    NombreMostrar = nombre,
                    Roles = roles.Count == 0 ? "Sin rol" : string.Join(", ", roles),
                    Telefono = telefono,
                    Estado = estado
                };

                if (string.IsNullOrWhiteSpace(modelo.Buscar) ||
                    item.Correo.Contains(modelo.Buscar, StringComparison.OrdinalIgnoreCase) ||
                    item.NombreMostrar.Contains(modelo.Buscar, StringComparison.OrdinalIgnoreCase))
                    modelo.Usuarios.Add(item);
            }
            return View(modelo);
        }

        // ============================================
        // SCRUM-48 - Editar datos de un usuario
        // ============================================
        [HttpGet]
        public async Task<IActionResult> EditarUsuario(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);
            var modelo = new EditarUsuarioAdminViewModel
            {
                UsuarioId = usuario.Id,
                Correo = usuario.Email ?? string.Empty,
                Rol = roles.Count == 0 ? "Sin rol" : string.Join(", ", roles),
                EsCliente = roles.Contains("Cliente")
            };

            if (modelo.EsCliente)
            {
                var persona = await _context.Personas.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.UsuarioId == usuario.Id);
                if (persona == null)
                    return NotFound("No hay una Persona vinculada a este cliente.");

                modelo.Nombre = persona.Nombre;
                modelo.PrimerApellido = persona.PrimerApellido;
                modelo.SegundoApellido = persona.SegundoApellido;
                modelo.Telefono = persona.Telefono;
                modelo.FechaNacimiento = persona.FechaNacimiento;
            }
            else
            {
                var claims = await _userManager.GetClaimsAsync(usuario);
                modelo.NombreCompleto = claims.FirstOrDefault(c => c.Type == "NombreCompleto")?.Value;
                modelo.Telefono = usuario.PhoneNumber;
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarUsuario(
            [Bind("UsuarioId,Nombre,PrimerApellido,SegundoApellido,NombreCompleto,Telefono,FechaNacimiento")]
            EditarUsuarioAdminViewModel modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.UsuarioId)) return BadRequest();
            var usuario = await _userManager.FindByIdAsync(modelo.UsuarioId);
            if (usuario == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);
            modelo.EsCliente = roles.Contains("Cliente");
            modelo.Correo = usuario.Email ?? string.Empty;
            modelo.Rol = roles.Count == 0 ? "Sin rol" : string.Join(", ", roles);

            Persona? persona = null;
            if (modelo.EsCliente)
            {
                persona = await _context.Personas.FirstOrDefaultAsync(p => p.UsuarioId == usuario.Id);
                if (persona == null)
                    return NotFound("No hay una Persona vinculada a este cliente.");

                if (string.IsNullOrWhiteSpace(modelo.Nombre))
                    ModelState.AddModelError(nameof(modelo.Nombre), "Ingresá el nombre.");
                if (string.IsNullOrWhiteSpace(modelo.PrimerApellido))
                    ModelState.AddModelError(nameof(modelo.PrimerApellido), "Ingresá el primer apellido.");
                if (modelo.FechaNacimiento.HasValue && modelo.FechaNacimiento.Value.Date > DateTime.UtcNow.Date)
                    ModelState.AddModelError(nameof(modelo.FechaNacimiento), "La fecha no puede ser futura.");
            }
            else if (string.IsNullOrWhiteSpace(modelo.NombreCompleto))
            {
                ModelState.AddModelError(nameof(modelo.NombreCompleto), "Ingresá el nombre completo.");
            }

            if (!ModelState.IsValid) return View(modelo);

            if (modelo.EsCliente)
            {
                // La edición del cliente afecta solo a Persona, como en SCRUM-47.
                persona!.Nombre = modelo.Nombre!.Trim();
                persona.PrimerApellido = modelo.PrimerApellido!.Trim();
                persona.SegundoApellido = string.IsNullOrWhiteSpace(modelo.SegundoApellido)
                    ? null : modelo.SegundoApellido.Trim();
                persona.Telefono = string.IsNullOrWhiteSpace(modelo.Telefono)
                    ? null : modelo.Telefono.Trim();
                persona.FechaNacimiento = modelo.FechaNacimiento?.Date;
                await _context.SaveChangesAsync();
            }
            else
            {
                // El nombre del personal fue guardado por el módulo del compañero
                // como claim NombreCompleto; el teléfono vive en AspNetUsers.
                // Ambos cambios quedan en una sola transacción de Identity.
                await using var transaccion = await _identityContext.Database.BeginTransactionAsync();
                var claims = await _userManager.GetClaimsAsync(usuario);
                var anterior = claims.FirstOrDefault(c => c.Type == "NombreCompleto");
                var nombreNuevo = modelo.NombreCompleto!.Trim();
                if (anterior == null || anterior.Value != nombreNuevo)
                {
                    var nuevo = new Claim("NombreCompleto", nombreNuevo);
                    var resultadoNombre = anterior == null
                        ? await _userManager.AddClaimAsync(usuario, nuevo)
                        : await _userManager.ReplaceClaimAsync(usuario, anterior, nuevo);
                    if (!resultadoNombre.Succeeded)
                    {
                        foreach (var error in resultadoNombre.Errors)
                            ModelState.AddModelError(string.Empty, error.Description);
                        return View(modelo);
                    }
                }

                var telefonoNuevo = string.IsNullOrWhiteSpace(modelo.Telefono)
                    ? null : modelo.Telefono.Trim();
                if (usuario.PhoneNumber != telefonoNuevo)
                {
                    var resultadoTelefono = await _userManager.SetPhoneNumberAsync(usuario, telefonoNuevo);
                    if (!resultadoTelefono.Succeeded)
                    {
                        foreach (var error in resultadoTelefono.Errors)
                            ModelState.AddModelError(string.Empty, error.Description);
                        return View(modelo);
                    }
                }
                await transaccion.CommitAsync();
            }

            TempData["UsuarioActualizado"] = "Los datos del usuario se guardaron correctamente.";
            return RedirectToAction(nameof(Usuarios));
        }

        public IActionResult Evaluaciones()
        {
            return View();
        }
        public IActionResult PlanesNutricionales()
        {
            return View();
        }
        public IActionResult Promocionesadmin()
        {
            return View();
        }
    }
}
