using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Services;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Controllers;

public class ConsultaSprint3Fila
{
    public long Id { get; set; }
    public int ClienteId { get; set; }
    public string Cliente { get; set; } = "";
    public string Asunto { get; set; } = "";
    public string Estado { get; set; } = "";
    public DateTime Fecha { get; set; }
    public int? HorasPrimeraRespuesta { get; set; }
}
public class MensajeSprint3Fila
{
    public string Autor { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public DateTime Fecha { get; set; }
}

[Authorize(Roles="Administrador,Cliente,Colaborador")]
public class ConsultasSprint3Controller : Controller
{
    private readonly Sprint3Db _db;
    private readonly AppDbContext _context;
    private readonly UserManager<IdentityUser> _users;
    public ConsultasSprint3Controller(AppDbContext context, UserManager<IdentityUser> users)
    { _context = context; _users = users; _db = new Sprint3Db(context); }

    private async Task<int?> PersonaActual()
    {
        string? uid = _users.GetUserId(User);
        if (string.IsNullOrEmpty(uid)) return null;
        return await _context.Personas.AsNoTracking().Where(p => p.UsuarioId == uid && p.Activo)
            .Select(p => (int?)p.PersonaId).FirstOrDefaultAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var personaId = await PersonaActual();
        bool cliente = User.IsInRole("Cliente");
        if (cliente && personaId == null) return Forbid();
        var sql = @"SELECT c.ConsultaId, c.ClienteId, c.Asunto, c.FechaCreacion,
          e.Nombre Estado, p.Nombre + ' ' + p.PrimerApellido Cliente,
          (SELECT DATEDIFF(HOUR,c.FechaCreacion,MIN(m.FechaMensaje)) FROM dbo.MensajeConsulta m
            WHERE m.ConsultaId=c.ConsultaId AND m.UsuarioId IS NOT NULL
              AND (m.AutorPersonaId IS NULL OR m.AutorPersonaId<>c.ClienteId)) HorasPrimeraRespuesta
          FROM dbo.Consulta c JOIN dbo.EstadoConsulta e ON e.EstadoConsultaId=c.EstadoConsultaId
          JOIN dbo.Persona p ON p.PersonaId=c.ClienteId
          WHERE (@cliente=0 OR c.ClienteId=@persona)
          ORDER BY c.FechaCreacion DESC";
        var filas = await _db.List(sql, r => new ConsultaSprint3Fila {
            Id=Sprint3Db.L(r,"ConsultaId"), ClienteId=Sprint3Db.I(r,"ClienteId"),
            Cliente=Sprint3Db.S(r,"Cliente"), Asunto=Sprint3Db.S(r,"Asunto"),
            Estado=Sprint3Db.S(r,"Estado"), Fecha=Sprint3Db.Dt(r,"FechaCreacion"),
            HorasPrimeraRespuesta=r["HorasPrimeraRespuesta"]==DBNull.Value ? null : Sprint3Db.I(r,"HorasPrimeraRespuesta")
        }, Sprint3Db.P("@cliente", cliente ? 1:0), Sprint3Db.P("@persona", personaId ?? 0));
        ViewBag.SoyCliente=cliente;
        return View(filas);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Cliente")]
    public async Task<IActionResult> Enviar(string asunto, string mensaje)
    {
        var persona = await PersonaActual();
        if (persona == null || !await _context.Clientes.AnyAsync(c=>c.IdCliente==persona.Value && c.CuentaActiva)) return Forbid();
        if (string.IsNullOrWhiteSpace(asunto) || asunto.Length>150 || string.IsNullOrWhiteSpace(mensaje) || mensaje.Length>2000)
        { TempData["S3Error"]="Ingresá un asunto y mensaje válidos."; return RedirectToAction(nameof(Index)); }
        // Transaction: la consulta y el primer mensaje se guardan o revierten juntos.
        var sql=@"SET XACT_ABORT ON;
          BEGIN TRY
           BEGIN TRAN;
           DECLARE @estado tinyint=(SELECT TOP 1 EstadoConsultaId FROM dbo.EstadoConsulta
              WHERE Activo=1 AND EsEstadoFinal=0 ORDER BY EstadoConsultaId);
           IF @estado IS NULL THROW 51000, 'Falta estado inicial de consulta.', 1;
           INSERT dbo.Consulta(ClienteId,EstadoConsultaId,Asunto,FechaCreacion)
             VALUES (@cliente,@estado,@asunto,SYSDATETIME());
           DECLARE @id bigint=CONVERT(bigint,SCOPE_IDENTITY());
           INSERT dbo.MensajeConsulta(ConsultaId,AutorPersonaId,UsuarioId,Mensaje,FechaMensaje)
             VALUES (@id,@cliente,@usuario,@mensaje,SYSDATETIME());
           COMMIT;
          END TRY BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK; THROW; END CATCH";
        await _db.Run(sql,Sprint3Db.P("@cliente",persona.Value),Sprint3Db.P("@asunto",asunto.Trim()),
            Sprint3Db.P("@mensaje",mensaje.Trim()),Sprint3Db.P("@usuario",_users.GetUserId(User)));
        TempData["S3Ok"]="Consulta enviada y guardada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(long id)
    {
        var persona = await PersonaActual();
        if (User.IsInRole("Cliente") && persona==null) return Forbid();
        var consulta = await _db.List(@"SELECT c.ConsultaId,c.ClienteId,c.Asunto,c.FechaCreacion,e.Nombre Estado,
          p.Nombre+' '+p.PrimerApellido Cliente FROM dbo.Consulta c JOIN dbo.EstadoConsulta e ON e.EstadoConsultaId=c.EstadoConsultaId
          JOIN dbo.Persona p ON p.PersonaId=c.ClienteId WHERE c.ConsultaId=@id",
          r=>new ConsultaSprint3Fila{Id=Sprint3Db.L(r,"ConsultaId"),ClienteId=Sprint3Db.I(r,"ClienteId"),Asunto=Sprint3Db.S(r,"Asunto"),Fecha=Sprint3Db.Dt(r,"FechaCreacion"),Estado=Sprint3Db.S(r,"Estado"),Cliente=Sprint3Db.S(r,"Cliente")}, Sprint3Db.P("@id",id));
        var item=consulta.FirstOrDefault(); if(item==null) return NotFound();
        if(User.IsInRole("Cliente") && item.ClienteId!=persona!.Value) return Forbid();
        ViewBag.Consulta=item;
        ViewBag.SoyCliente=User.IsInRole("Cliente");
        var mensajes=await _db.List(@"SELECT m.Mensaje,m.FechaMensaje,COALESCE(p.Nombre+' '+p.PrimerApellido, CASE WHEN m.UsuarioId IS NOT NULL THEN 'Personal WellnessHub' ELSE 'Sistema' END) Autor
          FROM dbo.MensajeConsulta m LEFT JOIN dbo.Persona p ON p.PersonaId=m.AutorPersonaId
          WHERE m.ConsultaId=@id ORDER BY m.FechaMensaje,m.MensajeConsultaId",
          r=>new MensajeSprint3Fila{Autor=Sprint3Db.S(r,"Autor"),Mensaje=Sprint3Db.S(r,"Mensaje"),Fecha=Sprint3Db.Dt(r,"FechaMensaje")},Sprint3Db.P("@id",id));
        return View(mensajes);
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Responder(long id,string mensaje)
    {
        var persona=await PersonaActual(); if(User.IsInRole("Cliente") && persona==null) return Forbid();
        if(string.IsNullOrWhiteSpace(mensaje)||mensaje.Length>2000){TempData["S3Error"]="El mensaje debe tener entre 1 y 2000 caracteres.";return RedirectToAction(nameof(Detalle),new{id});}
        var clienteId=await _db.Scalar<int?>("SELECT ClienteId FROM dbo.Consulta WHERE ConsultaId=@id",Sprint3Db.P("@id",id));
        if(clienteId==null) return NotFound();
        if(User.IsInRole("Cliente") && clienteId.Value!=persona!.Value) return Forbid();
        await _db.Run(@"INSERT dbo.MensajeConsulta(ConsultaId,AutorPersonaId,UsuarioId,Mensaje,FechaMensaje)
             VALUES(@id,@autor,@usuario,@mensaje,SYSDATETIME())",
             Sprint3Db.P("@id",id),Sprint3Db.P("@autor",persona),Sprint3Db.P("@usuario",_users.GetUserId(User)),Sprint3Db.P("@mensaje",mensaje.Trim()));
        TempData["S3Ok"]="Respuesta guardada.";
        return RedirectToAction(nameof(Detalle),new{id});
    }
}
