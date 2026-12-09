using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class AdminController
{
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Facturacion()
    {
        var db = new Sprint3Db(_context);

        var modelo = new FacturacionAdminViewModel();

        modelo.Facturas = await db.List(@"
            SELECT
                f.FacturaId,
                f.NumeroFactura,
                f.ClienteId,
                f.FechaEmision,
                ef.Codigo AS Estado,

                CONCAT_WS(' ',
                    pe.Nombre,
                    pe.PrimerApellido,
                    pe.SegundoApellido
                ) AS Cliente,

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

            INNER JOIN dbo.Persona pe
                ON pe.PersonaId = f.ClienteId

            ORDER BY f.FechaEmision DESC, f.FacturaId DESC",

            r => new FacturaAdminViewModel
            {
                FacturaId = Sprint3Db.L(r, "FacturaId"),
                NumeroFactura = Sprint3Db.L(r, "NumeroFactura"),
                ClienteId = Sprint3Db.I(r, "ClienteId"),
                Cliente = Sprint3Db.S(r, "Cliente"),
                FechaEmision = Sprint3Db.Dt(r, "FechaEmision"),
                Concepto = Sprint3Db.S(r, "Concepto"),
                Monto = Sprint3Db.D(r, "Monto"),
                MontoPagado = Sprint3Db.D(r, "MontoPagado"),
                Estado = Sprint3Db.S(r, "Estado")
            });

        return View(modelo);
    }


    // DESCARGAR FACTURA PDF

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> DescargarFactura(
        long id,
        [FromServices] FacturaPdfService pdfService)
    {
        var db = new Sprint3Db(_context);

        if (id <= 0)
            return BadRequest();

        // CONSULTAR INFORMACIÓN DE LA FACTURA

        var facturas = await db.List(@"
            SELECT
                f.FacturaId,
                f.NumeroFactura,
                f.ClienteId,
                f.FechaEmision,
                ef.Codigo AS Estado,

                CONCAT_WS(' ',
                    pe.Nombre,
                    pe.PrimerApellido,
                    pe.SegundoApellido
                ) AS NombreCliente,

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

            INNER JOIN dbo.Persona pe
                ON pe.PersonaId = f.ClienteId

            WHERE f.FacturaId = @facturaId
                AND ef.Codigo = 'EMITIDA'",

            r => new FacturaPdfViewModel
            {
                FacturaId = Sprint3Db.L(r, "FacturaId"),
                NumeroFactura = Sprint3Db.L(r, "NumeroFactura"),
                ClienteId = Sprint3Db.I(r, "ClienteId"),
                NombreCliente = Sprint3Db.S(r, "NombreCliente"),
                FechaEmision = Sprint3Db.Dt(r, "FechaEmision"),
                Estado = Sprint3Db.S(r, "Estado"),
                MetodoPago = Sprint3Db.S(r, "MetodoPago"),
                ReferenciaPago = Sprint3Db.S(r, "ReferenciaPago"),
                MontoPagado = Sprint3Db.D(r, "MontoPagado")
            },

            Sprint3Db.P("@facturaId", id));

        var factura = facturas.FirstOrDefault();

        if (factura == null)
            return NotFound("Factura no disponible.");


        // CONSULTAR DETALLES DE LA FACTURA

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
                FechaInicio =
                    Sprint3Db.Dt(r, "FechaInicio"),

                FechaVencimiento =
                    Sprint3Db.Dt(r, "FechaVencimiento")
            },

            Sprint3Db.P("@facturaId", id),
            Sprint3Db.P("@clienteId", factura.ClienteId));

        if (membresias.Count == 1)
        {
            factura.FechaInicio =
                membresias[0].FechaInicio;

            factura.FechaVencimiento =
                membresias[0].FechaVencimiento;
        }


        // GENERAR PDF

        var archivo = pdfService.Generar(factura);

        return File(
            archivo,
            "application/pdf",
            $"Factura-FAC-{factura.NumeroFactura:D6}.pdf");
    }
}