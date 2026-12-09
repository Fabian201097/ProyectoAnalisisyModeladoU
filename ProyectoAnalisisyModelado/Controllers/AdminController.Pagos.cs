using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class AdminController
{
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Pagos()
    {
        var db = new Sprint3Db(_context);

        var modelo = new PagosAdminViewModel();

        modelo.Pagos = await db.List(@"
            SELECT
                p.PagoId,
                p.ClienteId,

                CONCAT_WS(' ',
                    pe.Nombre,
                    pe.PrimerApellido,
                    pe.SegundoApellido
                ) AS Cliente,

                p.FechaPago,
                p.Monto,
                mp.Nombre AS MetodoPago,
                ep.Codigo AS Estado,
                p.Referencia,
                p.Observacion,

                COALESCE((
                    SELECT STRING_AGG(
                        CONVERT(nvarchar(max), df.Descripcion),
                        ', '
                    )
                    FROM dbo.PagoFactura pf

                    INNER JOIN dbo.DetalleFactura df
                        ON df.FacturaId = pf.FacturaId

                    WHERE pf.PagoId = p.PagoId

                ), 'Sin factura asociada') AS Concepto

            FROM dbo.Pago p

            INNER JOIN dbo.Cliente c
                ON c.ClienteId = p.ClienteId

            INNER JOIN dbo.Persona pe
                ON pe.PersonaId = c.ClienteId

            INNER JOIN dbo.MetodoPago mp
                ON mp.MetodoPagoId = p.MetodoPagoId

            INNER JOIN dbo.EstadoPago ep
                ON ep.EstadoPagoId = p.EstadoPagoId

            ORDER BY p.FechaPago DESC, p.PagoId DESC",

            r => new PagoAdminViewModel
            {
                PagoId = Sprint3Db.L(r, "PagoId"),
                ClienteId = Sprint3Db.I(r, "ClienteId"),
                Cliente = Sprint3Db.S(r, "Cliente"),
                Concepto = Sprint3Db.S(r, "Concepto"),
                FechaPago = Sprint3Db.Dt(r, "FechaPago"),
                Monto = Sprint3Db.D(r, "Monto"),
                MetodoPago = Sprint3Db.S(r, "MetodoPago"),
                Estado = Sprint3Db.S(r, "Estado"),
                Referencia = Sprint3Db.S(r, "Referencia"),
                Observacion = Sprint3Db.S(r, "Observacion")
            });

        modelo.MembresiasPendientes = await db.List(@"
    SELECT
        mc.MembresiaClienteId,
        mc.ClienteId,

        CONCAT_WS(' ',
            pe.Nombre,
            pe.PrimerApellido,
            pe.SegundoApellido
        ) AS Cliente,

        pm.Nombre AS NombrePlan,
        mc.PrecioAplicado AS Monto

    FROM dbo.MembresiaCliente mc

    INNER JOIN dbo.Cliente c
        ON c.ClienteId = mc.ClienteId

    INNER JOIN dbo.Persona pe
        ON pe.PersonaId = c.ClienteId

    INNER JOIN dbo.PlanMembresia pm
        ON pm.PlanMembresiaId = mc.PlanMembresiaId

    INNER JOIN dbo.EstadoMembresia em
        ON em.EstadoMembresiaId = mc.EstadoMembresiaId

    WHERE em.Codigo = 'PENDIENTE'
        AND c.Activo = 1
        AND pe.Activo = 1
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
                ON df.DetalleFacturaId = dfm.DetalleFacturaId

            INNER JOIN dbo.PagoFactura pf
                ON pf.FacturaId = df.FacturaId

            INNER JOIN dbo.Pago p
                ON p.PagoId = pf.PagoId

            INNER JOIN dbo.EstadoPago ep
                ON ep.EstadoPagoId = p.EstadoPagoId

            WHERE dfm.MembresiaClienteId =
                mc.MembresiaClienteId
            AND ep.Codigo = 'CONFIRMADO'
        )

    ORDER BY Cliente, NombrePlan",

    r => new MembresiaPendientePagoViewModel
    {
        MembresiaClienteId =
            Sprint3Db.L(r, "MembresiaClienteId"),

        ClienteId = Sprint3Db.I(r, "ClienteId"),
        Cliente = Sprint3Db.S(r, "Cliente"),
        NombrePlan = Sprint3Db.S(r, "NombrePlan"),
        Monto = Sprint3Db.D(r, "Monto")
    });

        return View(modelo);
    }
}