using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Services;
using Microsoft.Data.SqlClient;

namespace ProyectoAnalisisyModelado.Controllers;

public class MembresiaSolicitudSprint3
{
	public long Id { get; set; }
	public string Cliente { get; set; } = "";
	public string Plan { get; set; } = "";
	public string Estado { get; set; } = "";
	public decimal Precio { get; set; }
	public DateTime Inicio { get; set; }
	public DateTime Vencimiento { get; set; }
	public bool Aprobada { get; set; }
}
[Authorize(Roles = "Administrador")]
public class MembresiasGestionSprint3Controller : Controller
{
	private readonly Sprint3Db _db;
	private readonly UserManager<IdentityUser> _users;
	public MembresiasGestionSprint3Controller(AppDbContext db, UserManager<IdentityUser> users)
	{ _db = new Sprint3Db(db); _users = users; }

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		var filas = await _db.List(@"SELECT mc.MembresiaClienteId,mc.PrecioAplicado,mc.FechaInicio,mc.FechaVencimiento,
          p.Nombre+' '+p.PrimerApellido Cliente,pm.Nombre [Plan],em.Nombre Estado,
          CONVERT(bit,CASE WHEN EXISTS(SELECT 1 FROM dbo.HistorialEstadoMembresia h
             WHERE h.MembresiaClienteId=mc.MembresiaClienteId AND h.Observacion='APROBADA_PENDIENTE_PAGO') THEN 1 ELSE 0 END) Aprobada
          FROM dbo.MembresiaCliente mc JOIN dbo.Persona p ON p.PersonaId=mc.ClienteId
          JOIN dbo.PlanMembresia pm ON pm.PlanMembresiaId=mc.PlanMembresiaId
          JOIN dbo.EstadoMembresia em ON em.EstadoMembresiaId=mc.EstadoMembresiaId
          ORDER BY mc.MembresiaClienteId DESC",
		  r => new MembresiaSolicitudSprint3
		  {
			  Id = Sprint3Db.L(r, "MembresiaClienteId"),
			  Cliente = Sprint3Db.S(r, "Cliente"),
			  Plan = Sprint3Db.S(r, "Plan"),
			  Estado = Sprint3Db.S(r, "Estado"),
			  Precio = Sprint3Db.D(r, "PrecioAplicado"),
			  Inicio = Sprint3Db.Dt(r, "FechaInicio"),
			  Vencimiento = Sprint3Db.Dt(r, "FechaVencimiento"),
			  Aprobada = Convert.ToBoolean(r["Aprobada"])
		  });
		return View(filas);
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Resolver(long id, string decision)
	{
		if (id <= 0 || decision is not ("APROBAR" or "RECHAZAR")) return BadRequest();
		// EstadoMembresia en el respaldo no tiene APROBADA. La aprobación queda auditada
		// en HistorialEstadoMembresia y la solicitud sigue PENDIENTE hasta un pago verificado.
		var sql = @"SET XACT_ABORT ON; BEGIN TRY
           BEGIN TRAN;
           DECLARE @actual tinyint,@codigo varchar(20),@nuevo tinyint;
           SELECT @actual=mc.EstadoMembresiaId FROM dbo.MembresiaCliente mc WITH(UPDLOCK,HOLDLOCK) WHERE mc.MembresiaClienteId=@id;
           SELECT @codigo=UPPER(Codigo) FROM dbo.EstadoMembresia WHERE EstadoMembresiaId=@actual;
           IF @actual IS NULL THROW 51101,'No existe la solicitud.',1;
           IF @codigo<>'PENDIENTE' THROW 51102,'Solo se gestionan solicitudes pendientes.',1;
           IF @decision='APROBAR' BEGIN
              IF EXISTS(SELECT 1 FROM dbo.HistorialEstadoMembresia WHERE MembresiaClienteId=@id AND Observacion='APROBADA_PENDIENTE_PAGO')
                 THROW 51104,'Esta solicitud ya fue aprobada.',1;
              SET @nuevo=@actual;
           END ELSE BEGIN
              SELECT @nuevo=EstadoMembresiaId FROM dbo.EstadoMembresia WHERE Codigo='CANCELADA' AND Activo=1;
              IF @nuevo IS NULL THROW 51103,'No existe el estado CANCELADA.',1;
              UPDATE dbo.MembresiaCliente SET EstadoMembresiaId=@nuevo,FechaModificacion=SYSDATETIME()
                 WHERE MembresiaClienteId=@id;
           END;
           INSERT dbo.HistorialEstadoMembresia(MembresiaClienteId,EstadoMembresiaId,FechaCambio,UsuarioId,Observacion)
              VALUES(@id,@nuevo,SYSDATETIME(),@usuario,CASE WHEN @decision='APROBAR' THEN 'APROBADA_PENDIENTE_PAGO' ELSE 'RECHAZADA_POR_ADMIN' END);
           COMMIT; END TRY BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK; THROW; END CATCH";
		try
		{
			await _db.Run(sql, Sprint3Db.P("@id", id), Sprint3Db.P("@usuario", _users.GetUserId(User)), Sprint3Db.P("@decision", decision));
			TempData["S3Ok"] = decision == "APROBAR" ? "Solicitud aprobada; pendiente de pago confirmado." : "Solicitud rechazada.";
		}
		catch (SqlException ex) when (ex.Number is 51101 or 51102 or 51103 or 51104) { TempData["S3Error"] = ex.Message; }
		return RedirectToAction(nameof(Index));
	}


}
