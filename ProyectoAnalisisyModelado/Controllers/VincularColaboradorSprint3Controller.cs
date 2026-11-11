using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.Services;

namespace ProyectoAnalisisyModelado.Controllers;

public class VinculoColaboradorOpcion
{
    public int PersonaId { get; set; }
    public string Nombre { get; set; } = "";
}
public class VinculoColaboradorCuenta
{
    public string UsuarioId { get; set; } = "";
    public string Correo { get; set; } = "";
    public bool YaVinculado { get; set; }
}
public class TipoIdentificacionOpcion { public byte Id { get; set; } public string Nombre { get; set; } = ""; }
public class VincularColaboradorSprint3Vista
{
    public List<VinculoColaboradorOpcion> Personas { get; set; } = new();
    public List<VinculoColaboradorCuenta> Usuarios { get; set; } = new();
    public List<Servicio> Servicios { get; set; } = new();
    public List<TipoIdentificacionOpcion> TiposIdentificacion { get; set; } = new();
}

[Authorize(Roles = "Administrador")]
public class VincularColaboradorSprint3Controller : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<IdentityUser> _users;
    public VincularColaboradorSprint3Controller(AppDbContext db, UserManager<IdentityUser> users)
    { _db = db; _users = users; }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var personas = await (from c in _db.Colaboradores.AsNoTracking()
                              join p in _db.Personas.AsNoTracking() on c.ColaboradorId equals p.PersonaId
                              where c.Activo && p.Activo && p.UsuarioId == null
                              orderby p.Nombre, p.PrimerApellido
                              select new VinculoColaboradorOpcion
                              { PersonaId = p.PersonaId, Nombre = p.Nombre + " " + p.PrimerApellido })
                              .ToListAsync();
        var users = await _users.GetUsersInRoleAsync("Colaborador");
        var ids = users.Select(u => u.Id).ToList();
        var vinculados = await _db.Personas.AsNoTracking()
            .Where(p => p.UsuarioId != null && ids.Contains(p.UsuarioId))
            .Select(p => p.UsuarioId!).ToListAsync();
        return View(new VincularColaboradorSprint3Vista
        {
            Personas = personas,
            Servicios = await _db.Servicios.AsNoTracking().Where(s=>s.Activo).OrderBy(s=>s.Nombre).ToListAsync(),
            TiposIdentificacion = await CargarTiposIdentificacionAsync(),
            Usuarios = users.Select(u => new VinculoColaboradorCuenta
            {
                UsuarioId = u.Id,
                Correo = u.Email ?? u.UserName ?? "Cuenta sin correo",
                YaVinculado = vinculados.Contains(u.Id)
            }).OrderBy(u => u.Correo).ToList()
        });
    }

    // Comparte la conexión administrada por EF en vez de crear una nueva con SqlConnection.
    private async Task<List<TipoIdentificacionOpcion>> CargarTiposIdentificacionAsync()
    {
        var resultado = new List<TipoIdentificacionOpcion>();
        var conexion = _db.Database.GetDbConnection();
        var estabaAbierta = conexion.State == System.Data.ConnectionState.Open;
        if (!estabaAbierta)
            await _db.Database.OpenConnectionAsync();
        try
        {
            await using var comando = conexion.CreateCommand();
            comando.CommandText = @"SELECT TipoIdentificacionId, Nombre
                FROM dbo.TipoIdentificacion WHERE Activo=1 ORDER BY TipoIdentificacionId";
            await using var lector = await comando.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                resultado.Add(new TipoIdentificacionOpcion
                {
                    Id = Convert.ToByte(lector["TipoIdentificacionId"]),
                    Nombre = Convert.ToString(lector["Nombre"]) ?? string.Empty
                });
            }
        }
        finally
        {
            if (!estabaAbierta)
                await _db.Database.CloseConnectionAsync();
        }
        return resultado;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(string usuarioId, int personaId)
    {
        if (string.IsNullOrWhiteSpace(usuarioId) || personaId <= 0) return BadRequest();
        var usuario = await _users.FindByIdAsync(usuarioId);
        if (usuario == null || !await _users.IsInRoleAsync(usuario, "Colaborador")) return BadRequest();
        await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await _db.Personas.AnyAsync(p => p.UsuarioId == usuarioId))
        {
            TempData["S3Error"] = "La cuenta ya está asociada a una persona. No se cambió ningún vínculo.";
            return RedirectToAction(nameof(Index));
        }
        var persona = await (from c in _db.Colaboradores
                             join p in _db.Personas on c.ColaboradorId equals p.PersonaId
                             where c.Activo && p.Activo && p.UsuarioId == null && p.PersonaId == personaId
                             select p).FirstOrDefaultAsync();
        if (persona == null)
        {
            TempData["S3Error"] = "El registro ya está asociado o no es un colaborador activo.";
            return RedirectToAction(nameof(Index));
        }
        persona.UsuarioId = usuarioId;
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        TempData["S3Ok"] = "Cuenta vinculada correctamente. El colaborador ya puede consultar su propia agenda.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarOperativo(string usuarioId, byte tipoIdentificacionId,
      string numeroIdentificacion, string nombre, string primerApellido, string? segundoApellido, string? telefono)
    {
        if(string.IsNullOrWhiteSpace(usuarioId) || string.IsNullOrWhiteSpace(numeroIdentificacion) || numeroIdentificacion.Trim().Length is < 3 or > 40 ||
          string.IsNullOrWhiteSpace(nombre)||nombre.Trim().Length>100 || string.IsNullOrWhiteSpace(primerApellido)||primerApellido.Trim().Length>100)
        { TempData["S3Error"]="Revisá la identificación y el nombre del colaborador.";return RedirectToAction(nameof(Index)); }
        var usuario=await _users.FindByIdAsync(usuarioId);
        if(usuario==null||!await _users.IsInRoleAsync(usuario,"Colaborador")) return BadRequest();
        var db=new Sprint3Db(_db);
        if(await db.Scalar<int>("SELECT COUNT(*) FROM dbo.TipoIdentificacion WHERE TipoIdentificacionId=@id AND Activo=1",Sprint3Db.P("@id",tipoIdentificacionId))==0)
        {TempData["S3Error"]="Tipo de identificación no válido.";return RedirectToAction(nameof(Index));}
        if(await _db.Personas.AnyAsync(p=>p.UsuarioId==usuarioId))
        {TempData["S3Error"]="Esta cuenta ya tiene una persona vinculada. Usá la opción de asociación existente.";return RedirectToAction(nameof(Index));}
        if(await _db.Personas.AnyAsync(p=>p.TipoIdentificacionId==tipoIdentificacionId&&p.NumeroIdentificacion==numeroIdentificacion.Trim()))
        {TempData["S3Error"]="La identificación ya existe. Asociá el registro existente, no creés uno duplicado.";return RedirectToAction(nameof(Index));}
        await using var trans=await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var persona=new Persona{UsuarioId=usuarioId,TipoIdentificacionId=tipoIdentificacionId,
            NumeroIdentificacion=numeroIdentificacion.Trim(),Nombre=nombre.Trim(),PrimerApellido=primerApellido.Trim(),
            SegundoApellido=string.IsNullOrWhiteSpace(segundoApellido)?null:segundoApellido.Trim(),
            Telefono=string.IsNullOrWhiteSpace(telefono)?null:telefono.Trim(),Activo=true,FechaCreacion=DateTime.UtcNow};
        _db.Personas.Add(persona);await _db.SaveChangesAsync();
        _db.Colaboradores.Add(new Colaborador{ColaboradorId=persona.PersonaId,Activo=true,FechaIngreso=DateTime.Today});
        await _db.SaveChangesAsync();await trans.CommitAsync();
        TempData["S3Ok"]="Cuenta vinculada con el registro operativo. Ahora asignale servicios para que aparezca en reservas.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarServicio(string usuarioId,int servicioId)
    {
        var usuario=await _users.FindByIdAsync(usuarioId);
        if(usuario==null||!await _users.IsInRoleAsync(usuario,"Colaborador")) return BadRequest();
        var persona=await _db.Personas.AsNoTracking().Where(p=>p.UsuarioId==usuarioId&&p.Activo).Select(p=>(int?)p.PersonaId).FirstOrDefaultAsync();
        if(persona==null||!await _db.Colaboradores.AnyAsync(c=>c.ColaboradorId==persona.Value&&c.Activo))
        {TempData["S3Error"]="Primero registrá o vinculá al colaborador operativo.";return RedirectToAction(nameof(Index));}
        if(!await _db.Servicios.AnyAsync(s=>s.ServicioId==servicioId&&s.Activo))return BadRequest();
        var existe=await _db.ColaboradoresServicio.FirstOrDefaultAsync(s=>s.ColaboradorId==persona.Value&&s.ServicioId==servicioId);
        if(existe==null)_db.ColaboradoresServicio.Add(new ColaboradorServicio{
            ColaboradorId=persona.Value,ServicioId=servicioId,Activo=true,FechaAsignacion=DateTime.Today});
        else existe.Activo=true;
        await _db.SaveChangesAsync();
        TempData["S3Ok"]="Servicio asignado. Configurá ahora el horario del colaborador.";
        return RedirectToAction(nameof(Index));
    }

}
