using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class AdminController
{
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarPagoManual(
        long membresiaId,
        string metodoPago,
        string? referencia,
        string? observacion)
    {
        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        referencia = referencia?.Trim();
        observacion = observacion?.Trim();

        // VALIDAR MÉTODO DE PAGO

        if (metodoPago != "EFECTIVO" &&
            metodoPago != "SINPE_MOVIL" &&
            metodoPago != "TRANSFERENCIA")
        {
            TempData["PagoError"] =
                "Seleccioná un método de pago válido.";

            return RedirectToAction(nameof(Pagos));
        }

        if (metodoPago != "EFECTIVO" &&
            string.IsNullOrWhiteSpace(referencia))
        {
            TempData["PagoError"] =
                "Debés ingresar la referencia del pago.";

            return RedirectToAction(nameof(Pagos));
        }

        if ((referencia?.Length ?? 0) > 100 ||
            (observacion?.Length ?? 0) > 400)
        {
            TempData["PagoError"] =
                "La referencia u observación supera el límite permitido.";

            return RedirectToAction(nameof(Pagos));
        }

        if (string.IsNullOrWhiteSpace(referencia))
        {
            referencia =
                $"MAN-{Guid.NewGuid():N}".ToUpperInvariant();
        }

        try
        {
            var estrategia =
                _context.Database.CreateExecutionStrategy();

            await estrategia.ExecuteAsync(async () =>
            {
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var conexion = (SqlConnection)
                    _context.Database.GetDbConnection();

                var sqlTransaccion = (SqlTransaction)
                    transaccion.GetDbTransaction();

                // VALIDAR MEMBRESÍA

                const string consulta = @"
                    SELECT
                        mc.ClienteId,
                        mc.PrecioAplicado,
                        pm.Nombre,
                        pm.DuracionDias

                    FROM dbo.MembresiaCliente mc
                        WITH (UPDLOCK, HOLDLOCK)

                    INNER JOIN dbo.PlanMembresia pm
                        ON pm.PlanMembresiaId =
                            mc.PlanMembresiaId

                    INNER JOIN dbo.EstadoMembresia em
                        ON em.EstadoMembresiaId =
                            mc.EstadoMembresiaId

                    INNER JOIN dbo.Cliente c
                        ON c.ClienteId = mc.ClienteId

                    INNER JOIN dbo.Persona pe
                        ON pe.PersonaId = c.ClienteId

                    WHERE mc.MembresiaClienteId = @membresiaId
                        AND em.Codigo = 'PENDIENTE'
                        AND mc.PrecioAplicado > 0
                        AND c.Activo = 1
                        AND pe.Activo = 1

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
                                ON ep.EstadoPagoId =
                                    p.EstadoPagoId

                            WHERE dfm.MembresiaClienteId =
                                mc.MembresiaClienteId
                            AND ep.Codigo = 'CONFIRMADO'
                        );";

                int clienteId;
                decimal monto;
                string nombrePlan;
                int duracionDias;

                await using (var cmd = new SqlCommand(
                    consulta, conexion, sqlTransaccion))
                {
                    cmd.Parameters.AddWithValue(
                        "@membresiaId", membresiaId);

                    await using var reader =
                        await cmd.ExecuteReaderAsync();

                    if (!await reader.ReadAsync())
                    {
                        TempData["PagoError"] =
                            "La membresía no está disponible para pago.";

                        return;
                    }

                    clienteId =
                        Convert.ToInt32(reader["ClienteId"]);

                    monto =
                        Convert.ToDecimal(reader["PrecioAplicado"]);

                    nombrePlan =
                        Convert.ToString(reader["Nombre"]) ?? "";

                    duracionDias =
                        Convert.ToInt32(reader["DuracionDias"]);
                }

                // REGISTRAR PAGO Y GENERAR FACTURA

                const string sql = @"

                    SET XACT_ABORT ON;

                    DECLARE @metodoPagoId tinyint;
                    DECLARE @estadoPagoId tinyint;
                    DECLARE @estadoFacturaId tinyint;
                    DECLARE @estadoMembresiaId tinyint;

                    DECLARE @pagoId bigint;
                    DECLARE @facturaId bigint;
                    DECLARE @detalleFacturaId bigint;

                    SELECT @metodoPagoId = MetodoPagoId
                    FROM dbo.MetodoPago
                    WHERE Codigo = @metodoPago
                        AND Activo = 1;

                    SELECT @estadoPagoId = EstadoPagoId
                    FROM dbo.EstadoPago
                    WHERE Codigo = 'CONFIRMADO'
                        AND Activo = 1;

                    SELECT @estadoFacturaId = EstadoFacturaId
                    FROM dbo.EstadoFactura
                    WHERE Codigo = 'EMITIDA'
                        AND Activo = 1;

                    SELECT @estadoMembresiaId = EstadoMembresiaId
                    FROM dbo.EstadoMembresia
                    WHERE Codigo = 'ACTIVA'
                        AND Activo = 1;

                    IF @metodoPagoId IS NULL
                        OR @estadoPagoId IS NULL
                        OR @estadoFacturaId IS NULL
                        OR @estadoMembresiaId IS NULL
                    BEGIN
                        THROW 50001,
                            'Configuración de pago no disponible.', 1;
                    END;

                    -- VALIDAR REFERENCIA DUPLICADA

                    IF EXISTS (
                        SELECT 1
                        FROM dbo.Pago WITH (UPDLOCK, HOLDLOCK)
                        WHERE MetodoPagoId = @metodoPagoId
                            AND Referencia = @referencia
                            AND EstadoPagoId = @estadoPagoId
                    )
                    BEGIN
                        THROW 50002,
                            'La referencia de pago ya fue registrada.', 1;
                    END;

                    -- INSERTAR PAGO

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

                    -- INSERTAR FACTURA

                    INSERT INTO dbo.Factura (
                        ClienteId,
                        EstadoFacturaId,
                        Observacion
                    )
                    VALUES (
                        @clienteId,
                        @estadoFacturaId,
                        'Factura generada mediante pago manual'
                    );

                    SET @facturaId =
                        CONVERT(bigint, SCOPE_IDENTITY());

                    -- INSERTAR DETALLE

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

                    -- RELACIONAR FACTURA Y MEMBRESÍA

                    INSERT INTO dbo.DetalleFacturaMembresia (
                        DetalleFacturaId,
                        MembresiaClienteId
                    )
                    VALUES (
                        @detalleFacturaId,
                        @membresiaId
                    );

                    -- RELACIONAR PAGO Y FACTURA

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

                    -- ACTIVAR MEMBRESÍA

                    UPDATE dbo.MembresiaCliente
                    SET EstadoMembresiaId = @estadoMembresiaId,
                        FechaInicio = @fechaInicio,
                        FechaVencimiento = DATEADD(
                            DAY, @duracionDias, @fechaInicio),
                        FechaModificacion = SYSUTCDATETIME()

                    WHERE MembresiaClienteId = @membresiaId
                        AND ClienteId = @clienteId;

                    -- REGISTRAR HISTORIAL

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
                    );";

                await using (var cmd = new SqlCommand(
                    sql, conexion, sqlTransaccion))
                {
                    cmd.Parameters.AddWithValue(
                        "@clienteId", clienteId);

                    cmd.Parameters.AddWithValue(
                        "@membresiaId", membresiaId);

                    cmd.Parameters.AddWithValue(
                        "@metodoPago", metodoPago);

                    cmd.Parameters.AddWithValue(
                        "@monto", monto);

                    cmd.Parameters.AddWithValue(
                        "@referencia", referencia);

                    cmd.Parameters.AddWithValue(
                        "@observacion",
                        $"Pago manual registrado por administrador. {observacion}");

                    cmd.Parameters.AddWithValue(
                        "@descripcion",
                        $"Membresía {nombrePlan}");

                    cmd.Parameters.AddWithValue(
                        "@duracionDias", duracionDias);

                    cmd.Parameters.AddWithValue(
                        "@fechaInicio", DateTime.Today);

                    cmd.Parameters.AddWithValue(
                        "@usuarioId", usuarioId);

                    await cmd.ExecuteNonQueryAsync();
                }

                await transaccion.CommitAsync();

                TempData["PagoOk"] =
                    "Pago registrado correctamente. " +
                    "La membresía fue activada y se generó su factura.";
            });
        }
        catch (SqlException ex) when (ex.Number == 50002)
        {
            TempData["PagoError"] =
                "La referencia de pago ya fue registrada.";
        }
        catch (Exception ex)
        {
            HttpContext.RequestServices
                .GetRequiredService<ILogger<AdminController>>()
                .LogError(ex, "Error al registrar pago manual.");

            TempData["PagoError"] =
                "No fue posible confirmar el registro del pago. " +
                "Verificá el historial antes de reintentar.";
        }

        return RedirectToAction(nameof(Pagos));
    }
}