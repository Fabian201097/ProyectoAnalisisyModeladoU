using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class ClienteController
{
    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> Pagos()
    {
        var db = new Sprint3Db(_context);

        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        var persona = await _context.Personas
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.UsuarioId == usuarioId && p.Activo);

        if (persona == null || !await _context.Clientes
            .AnyAsync(c => c.IdCliente == persona.PersonaId
                && c.CuentaActiva))
        {
            return NotFound("No hay cliente activo asociado a la cuenta.");
        }

        var membresias = await db.List(@"
            SELECT TOP 1
                mc.MembresiaClienteId,
                pm.Nombre AS NombrePlan,
                pm.Descripcion,
                pm.DuracionDias,
                mc.PrecioAplicado,
                mc.FechaInicio,
                mc.FechaVencimiento,
                em.Codigo AS Estado,
                CONVERT(bit, CASE WHEN EXISTS (
                    SELECT 1
                    FROM dbo.HistorialEstadoMembresia h
                    WHERE h.MembresiaClienteId = mc.MembresiaClienteId
                    AND h.Observacion = 'APROBADA_PENDIENTE_PAGO'
                ) THEN 1 ELSE 0 END) AS Aprobada
            FROM dbo.MembresiaCliente mc
            INNER JOIN dbo.PlanMembresia pm
                ON pm.PlanMembresiaId = mc.PlanMembresiaId
            INNER JOIN dbo.EstadoMembresia em
                ON em.EstadoMembresiaId = mc.EstadoMembresiaId
            WHERE mc.ClienteId = @clienteId
                AND (
                    em.Codigo = 'PENDIENTE'
                    OR (
                        em.Codigo = 'ACTIVA'
                        AND mc.FechaVencimiento >= CONVERT(date, GETDATE())
                    )
                )
            ORDER BY
                CASE WHEN em.Codigo = 'ACTIVA' THEN 0 ELSE 1 END,
                mc.MembresiaClienteId DESC",

            r => new PagoMembresiaViewModel
            {
                MembresiaClienteId = Sprint3Db.L(r, "MembresiaClienteId"),
                NombrePlan = Sprint3Db.S(r, "NombrePlan"),
                Descripcion = Sprint3Db.S(r, "Descripcion"),
                DuracionDias = Sprint3Db.I(r, "DuracionDias"),
                Precio = Sprint3Db.D(r, "PrecioAplicado"),
                FechaInicio = Sprint3Db.Dt(r, "FechaInicio"),
                FechaVencimiento = Sprint3Db.Dt(r, "FechaVencimiento"),
                Estado = Sprint3Db.S(r, "Estado"),
                Aprobada = Convert.ToBoolean(r["Aprobada"]),
                TieneMembresia = true
            },

            Sprint3Db.P("@clienteId", persona.PersonaId));

        var modelo = membresias.FirstOrDefault()
            ?? new PagoMembresiaViewModel();

        modelo.ClienteId = persona.PersonaId;

        modelo.NombreCliente =
            $"{persona.Nombre} {persona.PrimerApellido} {persona.SegundoApellido}".Trim();

        modelo.PuedePagar =
            modelo.TieneMembresia &&
            modelo.Estado == "PENDIENTE" &&
            modelo.Aprobada &&
            modelo.Precio > 0;

        return View(modelo);
    }
    [Authorize(Roles = "Cliente")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcesarPagoSandbox(
    long membresiaId,
    string tarjetaPrueba,
    [FromServices] PagoSandboxService sandbox)
    {
        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        if (tarjetaPrueba != "APROBADA" &&
            tarjetaPrueba != "RECHAZADA")
        {
            TempData["PagoError"] = "Seleccioná una tarjeta de prueba válida.";
            return RedirectToAction(nameof(Pagos));
        }

        var persona = await _context.Personas
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.UsuarioId == usuarioId && p.Activo);

        if (persona == null || !await _context.Clientes
            .AnyAsync(c => c.IdCliente == persona.PersonaId
                && c.CuentaActiva))
        {
            return NotFound("No hay cliente activo asociado a la cuenta.");
        }

        var clienteId = persona.PersonaId;

        try
        {
            var estrategia = _context.Database.CreateExecutionStrategy();

            await estrategia.ExecuteAsync(async () =>
            {
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var conexion = (SqlConnection)
                    _context.Database.GetDbConnection();

                var sqlTransaccion = (SqlTransaction)
                    transaccion.GetDbTransaction();

                // Validar membresía y aprobación administrativa.

                const string consulta = @"
                SELECT
                    mc.PrecioAplicado,
                    pm.Nombre,
                    pm.DuracionDias
                FROM dbo.MembresiaCliente mc
                    WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.PlanMembresia pm
                    ON pm.PlanMembresiaId = mc.PlanMembresiaId
                INNER JOIN dbo.EstadoMembresia em
                    ON em.EstadoMembresiaId = mc.EstadoMembresiaId
                WHERE mc.MembresiaClienteId = @membresiaId
                    AND mc.ClienteId = @clienteId
                    AND em.Codigo = 'PENDIENTE'
                    AND mc.PrecioAplicado > 0
                    AND EXISTS (
                        SELECT 1
                        FROM dbo.HistorialEstadoMembresia h
                        WHERE h.MembresiaClienteId =
                            mc.MembresiaClienteId
                        AND h.Observacion =
                            'APROBADA_PENDIENTE_PAGO'
                    )
                    AND NOT EXISTS (
                        SELECT 1
                        FROM dbo.DetalleFacturaMembresia dfm
                        INNER JOIN dbo.DetalleFactura df
                            ON df.DetalleFacturaId =
                                dfm.DetalleFacturaId
                        INNER JOIN dbo.PagoFactura pf
                            ON pf.FacturaId = df.FacturaId
                        INNER JOIN dbo.Pago p
                            ON p.PagoId = pf.PagoId
                        INNER JOIN dbo.EstadoPago ep
                            ON ep.EstadoPagoId = p.EstadoPagoId
                        WHERE dfm.MembresiaClienteId =
                            mc.MembresiaClienteId
                        AND ep.Codigo = 'CONFIRMADO'
                    );";

                decimal monto;
                string nombrePlan;
                int duracionDias;

                await using (var cmd = new SqlCommand(
                    consulta, conexion, sqlTransaccion))
                {
                    cmd.Parameters.AddWithValue(
                        "@membresiaId", membresiaId);

                    cmd.Parameters.AddWithValue(
                        "@clienteId", clienteId);

                    await using var reader =
                        await cmd.ExecuteReaderAsync();

                    if (!await reader.ReadAsync())
                    {
                        TempData["PagoError"] =
                            "La membresía no está disponible para pago.";

                        return;
                    }

                    monto = Convert.ToDecimal(reader["PrecioAplicado"]);
                    nombrePlan = Convert.ToString(reader["Nombre"]) ?? "";
                    duracionDias = Convert.ToInt32(reader["DuracionDias"]);
                }

                // Procesar el pago mediante WellnessPay Sandbox.

                var resultado = sandbox.ProcesarPago(
                    monto, tarjetaPrueba);

                // Registrar el pago y, si fue aprobado,
                // generar factura y activar membresía.

                const string sql = @"
                DECLARE @metodoPagoId tinyint;
                DECLARE @estadoPagoId tinyint;
                DECLARE @pagoId bigint;
                DECLARE @facturaId bigint;
                DECLARE @detalleFacturaId bigint;
                DECLARE @estadoFacturaId tinyint;
                DECLARE @estadoMembresiaId tinyint;

                SELECT @metodoPagoId = MetodoPagoId
                FROM dbo.MetodoPago
                WHERE Codigo = 'SANDBOX'
                    AND Activo = 1;

                SELECT @estadoPagoId = EstadoPagoId
                FROM dbo.EstadoPago
                WHERE Codigo = CASE
                    WHEN @aprobado = 1 THEN 'CONFIRMADO'
                    ELSE 'RECHAZADO'
                END
                AND Activo = 1;

                INSERT INTO dbo.Pago (
                    ClienteId,
                    MetodoPagoId,
                    EstadoPagoId,
                    Monto,
                    Referencia,
                    Observacion
                )
                VALUES (
                    @clienteId,
                    @metodoPagoId,
                    @estadoPagoId,
                    @monto,
                    @referencia,
                    @observacion
                );

                SET @pagoId =
                    CONVERT(bigint, SCOPE_IDENTITY());

                IF @aprobado = 1
                BEGIN

                    SELECT @estadoFacturaId = EstadoFacturaId
                    FROM dbo.EstadoFactura
                    WHERE Codigo = 'EMITIDA'
                        AND Activo = 1;

                    INSERT INTO dbo.Factura (
                        ClienteId,
                        EstadoFacturaId,
                        Observacion
                    )
                    VALUES (
                        @clienteId,
                        @estadoFacturaId,
                        'Factura generada mediante WellnessPay Sandbox'
                    );

                    SET @facturaId =
                        CONVERT(bigint, SCOPE_IDENTITY());

                    INSERT INTO dbo.DetalleFactura (
                        FacturaId,
                        Descripcion,
                        Cantidad,
                        PrecioUnitario,
                        DescuentoMonto,
                        ImpuestoMonto
                    )
                    VALUES (
                        @facturaId,
                        @descripcion,
                        1,
                        @monto,
                        0,
                        0
                    );

                    SET @detalleFacturaId =
                        CONVERT(bigint, SCOPE_IDENTITY());

                    INSERT INTO dbo.DetalleFacturaMembresia (
                        DetalleFacturaId,
                        MembresiaClienteId
                    )
                    VALUES (
                        @detalleFacturaId,
                        @membresiaId
                    );

                    INSERT INTO dbo.PagoFactura (
                        PagoId,
                        FacturaId,
                        MontoAplicado
                    )
                    VALUES (
                        @pagoId,
                        @facturaId,
                        @monto
                    );

                    SELECT @estadoMembresiaId =
                        EstadoMembresiaId
                    FROM dbo.EstadoMembresia
                    WHERE Codigo = 'ACTIVA'
                        AND Activo = 1;

                    UPDATE dbo.MembresiaCliente
                    SET EstadoMembresiaId = @estadoMembresiaId,
                        FechaInicio = @fechaInicio,
                        FechaVencimiento = DATEADD(
                            DAY, @duracionDias, @fechaInicio),
                        FechaModificacion = SYSUTCDATETIME()
                    WHERE MembresiaClienteId = @membresiaId
                        AND ClienteId = @clienteId;

                    INSERT INTO dbo.HistorialEstadoMembresia (
                        MembresiaClienteId,
                        EstadoMembresiaId,
                        FechaCambio,
                        UsuarioId,
                        Observacion
                    )
                    VALUES (
                        @membresiaId,
                        @estadoMembresiaId,
                        SYSUTCDATETIME(),
                        @usuarioId,
                        CONCAT('PAGO_CONFIRMADO_ID:', @pagoId)
                    );

                END;";

                await using (var cmd = new SqlCommand(
                    sql, conexion, sqlTransaccion))
                {
                    cmd.Parameters.AddWithValue(
                        "@clienteId", clienteId);

                    cmd.Parameters.AddWithValue(
                        "@membresiaId", membresiaId);

                    cmd.Parameters.AddWithValue(
                        "@monto", monto);

                    cmd.Parameters.AddWithValue(
                        "@aprobado", resultado.Aprobado);

                    cmd.Parameters.AddWithValue(
                        "@referencia", resultado.Referencia);

                    cmd.Parameters.AddWithValue(
                        "@observacion", resultado.Mensaje);

                    cmd.Parameters.AddWithValue(
                        "@descripcion", $"Membresía {nombrePlan}");

                    cmd.Parameters.AddWithValue(
                        "@duracionDias", duracionDias);

                    cmd.Parameters.AddWithValue(
                        "@fechaInicio", DateTime.Today);

                    cmd.Parameters.AddWithValue(
                        "@usuarioId", usuarioId);

                    await cmd.ExecuteNonQueryAsync();
                }

                await transaccion.CommitAsync();

                if (resultado.Aprobado)
                {
                    TempData["PagoOk"] =
                        "Pago realizado correctamente. " +
                        "Tu membresía ha sido activada y " +
                        "se ha generado la factura.";
                }
                else
                {
                    TempData["PagoError"] = resultado.Mensaje;
                }
            });
        }
        catch (Exception ex)
        {
            HttpContext.RequestServices
                .GetRequiredService<ILogger<ClienteController>>()
                .LogError(ex, "Error al procesar pago Sandbox.");

            TempData["PagoError"] =
                "No fue posible confirmar el resultado del pago. " +
                "Consultá el estado de tu membresía antes de reintentar.";
        }

        return RedirectToAction(nameof(Pagos));
    }
}