using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class ClienteController
{
    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> Facturacion()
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
            return NotFound(
                "No hay cliente activo asociado a la cuenta.");
        }

        var clienteId = persona.PersonaId;

        var modelo = new FacturacionClienteViewModel
        {
            NombreCliente =
                $"{persona.Nombre} {persona.PrimerApellido} " +
                $"{persona.SegundoApellido}"
        };

        // CONSULTAR FACTURAS DEL CLIENTE

        modelo.Facturas = await db.List(@"
            SELECT
                f.FacturaId,
                f.NumeroFactura,
                f.FechaEmision,
                ef.Codigo AS Estado,

                COALESCE((
                    SELECT STRING_AGG(
                        CONVERT(nvarchar(max), df.Descripcion), ', ')
                    FROM dbo.DetalleFactura df
                    WHERE df.FacturaId = f.FacturaId
                ), '') AS Concepto,

                COALESCE((
                    SELECT SUM(df.TotalLinea)
                    FROM dbo.DetalleFactura df
                    WHERE df.FacturaId = f.FacturaId
                ), 0) AS Monto,

                COALESCE((
                    SELECT SUM(pf.MontoAplicado)
                    FROM dbo.PagoFactura pf
                    INNER JOIN dbo.Pago p
                        ON p.PagoId = pf.PagoId
                    INNER JOIN dbo.EstadoPago ep
                        ON ep.EstadoPagoId = p.EstadoPagoId
                    WHERE pf.FacturaId = f.FacturaId
                        AND p.ClienteId = f.ClienteId
                        AND ep.Codigo = 'CONFIRMADO'
                ), 0) AS MontoPagado

            FROM dbo.Factura f
            INNER JOIN dbo.EstadoFactura ef
                ON ef.EstadoFacturaId = f.EstadoFacturaId

            WHERE f.ClienteId = @clienteId

            ORDER BY f.FechaEmision DESC, f.FacturaId DESC",

            r => new FacturaClienteViewModel
            {
                FacturaId = Sprint3Db.L(r, "FacturaId"),
                NumeroFactura = Sprint3Db.L(r, "NumeroFactura"),
                FechaEmision = Sprint3Db.Dt(r, "FechaEmision"),
                Concepto = Sprint3Db.S(r, "Concepto"),
                Monto = Sprint3Db.D(r, "Monto"),
                MontoPagado = Sprint3Db.D(r, "MontoPagado"),
                Estado = Sprint3Db.S(r, "Estado")
            },

            Sprint3Db.P("@clienteId", clienteId));

        // CONSULTAR MEMBRESÍA ACTIVA

        var membresias = await db.List(@"
            SELECT TOP 1
                pm.Nombre,
                mc.FechaVencimiento

            FROM dbo.MembresiaCliente mc

            INNER JOIN dbo.PlanMembresia pm
                ON pm.PlanMembresiaId = mc.PlanMembresiaId

            INNER JOIN dbo.EstadoMembresia em
                ON em.EstadoMembresiaId = mc.EstadoMembresiaId

            WHERE mc.ClienteId = @clienteId
                AND em.Codigo = 'ACTIVA'
                AND mc.FechaInicio <= CONVERT(date, GETDATE())
                AND mc.FechaVencimiento >= CONVERT(date, GETDATE())

            ORDER BY mc.MembresiaClienteId DESC",

            r => new
            {
                Nombre = Sprint3Db.S(r, "Nombre"),
                FechaVencimiento =
                    Sprint3Db.Dt(r, "FechaVencimiento")
            },

            Sprint3Db.P("@clienteId", clienteId));

        var membresia = membresias.FirstOrDefault();

        if (membresia != null)
        {
            modelo.MembresiaActual = membresia.Nombre;
            modelo.FechaVencimiento = membresia.FechaVencimiento;
        }

        // CONSULTAR ÚLTIMO PAGO CONFIRMADO

        var pagos = await db.List(@"
            SELECT TOP 1
                p.FechaPago,
                mp.Nombre AS MetodoPago

            FROM dbo.Pago p

            INNER JOIN dbo.MetodoPago mp
                ON mp.MetodoPagoId = p.MetodoPagoId

            INNER JOIN dbo.EstadoPago ep
                ON ep.EstadoPagoId = p.EstadoPagoId

            WHERE p.ClienteId = @clienteId
                AND ep.Codigo = 'CONFIRMADO'

            ORDER BY p.FechaPago DESC, p.PagoId DESC",

            r => new
            {
                FechaPago = Sprint3Db.Dt(r, "FechaPago"),
                MetodoPago = Sprint3Db.S(r, "MetodoPago")
            },

            Sprint3Db.P("@clienteId", clienteId));

        var ultimoPago = pagos.FirstOrDefault();

        if (ultimoPago != null)
        {
            modelo.FechaUltimoPago = ultimoPago.FechaPago;
            modelo.UltimoMetodoPago = ultimoPago.MetodoPago;
        }

        return View(modelo);
    }
    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> DescargarFactura(
    long id,
    [FromServices] FacturaPdfService pdfService)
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
            return NotFound("Cliente no encontrado.");
        }

        // CONSULTAR FACTURA Y VALIDAR PROPIETARIO

        var facturas = await db.List(@"
        SELECT
            f.FacturaId,
            f.NumeroFactura,
            f.ClienteId,
            f.FechaEmision,
            ef.Codigo AS Estado,

            COALESCE((
                SELECT STRING_AGG(
                    CONVERT(nvarchar(max), mp.Nombre), ', ')
                FROM dbo.PagoFactura pf
                INNER JOIN dbo.Pago p
                    ON p.PagoId = pf.PagoId
                INNER JOIN dbo.MetodoPago mp
                    ON mp.MetodoPagoId = p.MetodoPagoId
                INNER JOIN dbo.EstadoPago ep
                    ON ep.EstadoPagoId = p.EstadoPagoId
                WHERE pf.FacturaId = f.FacturaId
                    AND p.ClienteId = f.ClienteId
                    AND ep.Codigo = 'CONFIRMADO'
            ), 'Sin pago confirmado') AS MetodoPago,

            COALESCE((
                SELECT STRING_AGG(
                    CONVERT(nvarchar(max), p.Referencia), ', ')
                FROM dbo.PagoFactura pf
                INNER JOIN dbo.Pago p
                    ON p.PagoId = pf.PagoId
                INNER JOIN dbo.EstadoPago ep
                    ON ep.EstadoPagoId = p.EstadoPagoId
                WHERE pf.FacturaId = f.FacturaId
                    AND p.ClienteId = f.ClienteId
                    AND ep.Codigo = 'CONFIRMADO'
            ), 'Sin referencia') AS ReferenciaPago,

            COALESCE((
                SELECT SUM(pf.MontoAplicado)
                FROM dbo.PagoFactura pf
                INNER JOIN dbo.Pago p
                    ON p.PagoId = pf.PagoId
                INNER JOIN dbo.EstadoPago ep
                    ON ep.EstadoPagoId = p.EstadoPagoId
                WHERE pf.FacturaId = f.FacturaId
                    AND p.ClienteId = f.ClienteId
                    AND ep.Codigo = 'CONFIRMADO'
            ), 0) AS MontoPagado

        FROM dbo.Factura f

        INNER JOIN dbo.EstadoFactura ef
            ON ef.EstadoFacturaId = f.EstadoFacturaId

        WHERE f.FacturaId = @facturaId
            AND f.ClienteId = @clienteId
            AND ef.Codigo = 'EMITIDA'",

            r => new FacturaPdfViewModel
            {
                FacturaId = Sprint3Db.L(r, "FacturaId"),
                NumeroFactura = Sprint3Db.L(r, "NumeroFactura"),
                ClienteId = Sprint3Db.I(r, "ClienteId"),
                FechaEmision = Sprint3Db.Dt(r, "FechaEmision"),
                Estado = Sprint3Db.S(r, "Estado"),
                MetodoPago = Sprint3Db.S(r, "MetodoPago"),
                ReferenciaPago = Sprint3Db.S(r, "ReferenciaPago"),
                MontoPagado = Sprint3Db.D(r, "MontoPagado")
            },

            Sprint3Db.P("@facturaId", id),
            Sprint3Db.P("@clienteId", persona.PersonaId));

        var factura = facturas.FirstOrDefault();

        if (factura == null)
            return NotFound("Factura no disponible.");

        factura.NombreCliente =
            $"{persona.Nombre} {persona.PrimerApellido} " +
            $"{persona.SegundoApellido}";

        // CONSULTAR DETALLES

        factura.Detalles = await db.List(@"
        SELECT
            Descripcion,
            Cantidad,
            PrecioUnitario,
            DescuentoMonto,
            ImpuestoMonto,
            TotalLinea

        FROM dbo.DetalleFactura

        WHERE FacturaId = @facturaId

        ORDER BY DetalleFacturaId",

            r => new DetalleFacturaPdfViewModel
            {
                Descripcion = Sprint3Db.S(r, "Descripcion"),
                Cantidad = Sprint3Db.D(r, "Cantidad"),
                PrecioUnitario = Sprint3Db.D(r, "PrecioUnitario"),
                Descuento = Sprint3Db.D(r, "DescuentoMonto"),
                Impuesto = Sprint3Db.D(r, "ImpuestoMonto"),
                Total = Sprint3Db.D(r, "TotalLinea")
            },

            Sprint3Db.P("@facturaId", id));

        // CONSULTAR VIGENCIA DE MEMBRESÍA

        var membresias = await db.List(@"
        SELECT DISTINCT
            mc.FechaInicio,
            mc.FechaVencimiento

        FROM dbo.DetalleFactura df

        INNER JOIN dbo.DetalleFacturaMembresia dfm
            ON dfm.DetalleFacturaId = df.DetalleFacturaId

        INNER JOIN dbo.MembresiaCliente mc
            ON mc.MembresiaClienteId = dfm.MembresiaClienteId

        WHERE df.FacturaId = @facturaId
            AND mc.ClienteId = @clienteId",

            r => new
            {
                FechaInicio = Sprint3Db.Dt(r, "FechaInicio"),
                FechaVencimiento = Sprint3Db.Dt(r, "FechaVencimiento")
            },

            Sprint3Db.P("@facturaId", id),
            Sprint3Db.P("@clienteId", persona.PersonaId));

        if (membresias.Count == 1)
        {
            factura.FechaInicio = membresias[0].FechaInicio;
            factura.FechaVencimiento = membresias[0].FechaVencimiento;
        }

        // GENERAR Y DESCARGAR PDF

        var archivo = pdfService.Generar(factura);

        return File(
            archivo,
            "application/pdf",
            $"Factura-FAC-{factura.NumeroFactura:D6}.pdf");
    }

}