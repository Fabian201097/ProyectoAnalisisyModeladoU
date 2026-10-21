using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

[Authorize(Roles = "Cliente,Administrador,Colaborador")]
public class PerfilInstructorController : Controller
{
    private const int MaximoFotoBytes = 2 * 1024 * 1024;
    private readonly IdentityAppDbContext _db;
    private readonly UserManager<IdentityUser> _usuarios;

    public PerfilInstructorController(
        IdentityAppDbContext db,
        UserManager<IdentityUser> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }

    // Vista del instructor: solo modifica SU cuenta, nunca un ID recibido por URL.
    [Authorize(Roles = "Colaborador")]
    [HttpGet]
    public async Task<IActionResult> Editar()
    {
        var usuario = await _usuarios.GetUserAsync(User);
        if (usuario == null) return Challenge();

        var perfil = await _db.PerfilesInstructor.AsNoTracking()
            .Where(p => p.UsuarioId == usuario.Id)
            .Select(p => new { p.Especialidad, p.Certificaciones, TieneFoto = p.FotoBytes != null })
            .FirstOrDefaultAsync();

        return View(new EditarPerfilInstructorViewModel
        {
            UsuarioId = usuario.Id,
            Especialidad = perfil?.Especialidad ?? "",
            Certificaciones = perfil?.Certificaciones,
            TieneFoto = perfil?.TieneFoto ?? false
        });
    }

    [Authorize(Roles = "Colaborador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Editar(EditarPerfilInstructorViewModel modelo)
    {
        var usuario = await _usuarios.GetUserAsync(User);
        if (usuario == null) return Challenge();
        modelo.UsuarioId = usuario.Id;

        var perfil = await _db.PerfilesInstructor
            .FirstOrDefaultAsync(p => p.UsuarioId == usuario.Id);
        modelo.TieneFoto = perfil?.FotoBytes != null;

        if (string.IsNullOrWhiteSpace(modelo.Especialidad))
            ModelState.AddModelError(nameof(modelo.Especialidad), "Indicá tu especialidad profesional.");

        byte[]? imagen = null;
        string? imagenMime = null;
        if (modelo.Foto != null && modelo.Foto.Length > 0)
        {
            if (modelo.Foto.Length > MaximoFotoBytes)
            {
                ModelState.AddModelError(nameof(modelo.Foto), "La fotografía debe pesar máximo 2 MB.");
            }
            else
            {
                await using var ms = new MemoryStream();
                await modelo.Foto.CopyToAsync(ms);
                imagen = ms.ToArray();
                // No confiamos en la extensión ni en el ContentType enviado por el navegador.
                imagenMime = DetectarTipoImagen(imagen);
                if (imagenMime == null)
                    ModelState.AddModelError(nameof(modelo.Foto), "Subí una fotografía JPG, PNG o WebP válida.");
            }
        }

        if (!ModelState.IsValid) return View(modelo);

        if (perfil == null)
        {
            perfil = new PerfilInstructor { UsuarioId = usuario.Id };
            _db.PerfilesInstructor.Add(perfil);
        }

        perfil.Especialidad = modelo.Especialidad.Trim();
        perfil.Certificaciones = string.IsNullOrWhiteSpace(modelo.Certificaciones)
            ? null : modelo.Certificaciones.Trim();
        perfil.FechaActualizacion = DateTime.UtcNow;
        if (imagen != null && imagenMime != null)
        {
            perfil.FotoBytes = imagen;
            perfil.FotoMime = imagenMime;
        }

        await _db.SaveChangesAsync();
        TempData["PerfilInstructorOK"] = "Tu perfil profesional se actualizó correctamente.";
        return RedirectToAction(nameof(Editar));
    }

    // Disponible solo para usuarios autenticados con rol Cliente o Administrador.
    [Authorize(Roles = "Cliente,Administrador")]
    [HttpGet]
    public async Task<IActionResult> Lista()
    {
        var colaboradores = await _usuarios.GetUsersInRoleAsync("Colaborador");
        var ids = colaboradores.Select(u => u.Id).ToArray();
        var perfiles = await _db.PerfilesInstructor.AsNoTracking()
            .Where(p => ids.Contains(p.UsuarioId))
            .Select(p => new { p.UsuarioId, p.Especialidad, TieneFoto = p.FotoBytes != null })
            .ToDictionaryAsync(p => p.UsuarioId);

        var resultado = new List<InstructorListadoViewModel>();
        foreach (var usuario in colaboradores)
        {
            var claims = await _usuarios.GetClaimsAsync(usuario);
            perfiles.TryGetValue(usuario.Id, out var perfil);
            resultado.Add(new InstructorListadoViewModel
            {
                UsuarioId = usuario.Id,
                Nombre = claims.FirstOrDefault(c => c.Type == "NombreCompleto")?.Value
                    ?? usuario.UserName ?? "Instructor",
                Especialidad = perfil?.Especialidad,
                TieneFoto = perfil?.TieneFoto ?? false
            });
        }

        return View(resultado.OrderBy(x => x.Nombre).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();
        var usuario = await _usuarios.FindByIdAsync(id);
        if (usuario == null || !await _usuarios.IsInRoleAsync(usuario, "Colaborador"))
            return NotFound();

        var perfil = await _db.PerfilesInstructor.AsNoTracking()
            .Where(p => p.UsuarioId == id)
            .Select(p => new { p.Especialidad, p.Certificaciones, TieneFoto = p.FotoBytes != null })
            .FirstOrDefaultAsync();
        if (perfil == null) return NotFound();

        var claims = await _usuarios.GetClaimsAsync(usuario);
        return View(new InstructorDetalleViewModel
        {
            UsuarioId = id,
            Nombre = claims.FirstOrDefault(c => c.Type == "NombreCompleto")?.Value
                ?? usuario.UserName ?? "Instructor",
            Especialidad = perfil.Especialidad,
            Certificaciones = perfil.Certificaciones,
            TieneFoto = perfil.TieneFoto
        });
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Foto(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();
        var usuario = await _usuarios.FindByIdAsync(id);
        if (usuario == null || !await _usuarios.IsInRoleAsync(usuario, "Colaborador"))
            return NotFound();

        var foto = await _db.PerfilesInstructor.AsNoTracking()
            .Where(p => p.UsuarioId == id)
            .Select(p => new { p.FotoBytes, p.FotoMime })
            .FirstOrDefaultAsync();
        if (foto?.FotoBytes == null || foto.FotoMime == null) return NotFound();
        if (foto.FotoMime is not ("image/jpeg" or "image/png" or "image/webp"))
            return NotFound();
        return File(foto.FotoBytes, foto.FotoMime);
    }

    private static string? DetectarTipoImagen(byte[] bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return "image/jpeg";
        if (bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            return "image/png";
        if (bytes.Length >= 12 && bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8)
            && bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            return "image/webp";
        return null;
    }
}
