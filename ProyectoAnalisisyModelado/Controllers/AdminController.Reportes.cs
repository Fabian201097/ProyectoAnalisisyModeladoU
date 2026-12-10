using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProyectoAnalisisyModelado.Services;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

// Reportes operativos. Se mantiene separado del controlador principal y de SesionesUsuarios.
public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> ReportesOperativos(DateTime? fechaDesde, DateTime? fechaHasta)
    {
        var desde = (fechaDesde ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)).Date;
        var hasta = (fechaHasta ?? DateTime.Today).Date;
        if (desde > hasta)
        {
            ModelState.AddModelError(string.Empty, "La fecha inicial no puede ser posterior a la fecha final.");
            (desde, hasta) = (hasta, desde);
        }

        var modelo = await ObtenerReporteAsync(desde, hasta);
        return View("Dashboard", modelo);
    }

    // Conserva la ruta Admin/Dashboard existente y reemplaza el contenido ficticio por datos reales.
    private static SqlParameter[] Rango(DateTime desde, DateTime hastaExclusivo) => new[] { Sprint3Db.P("@desde", desde), Sprint3Db.P("@hasta", hastaExclusivo) };

    private async Task<ReportesOperativosViewModel> ObtenerReporteAsync(DateTime desde, DateTime hasta)
    {
        var db = new Sprint3Db(_context);
        var hastaExclusivo = hasta.AddDays(1);

        var m = new ReportesOperativosViewModel { FechaDesde = desde, FechaHasta = hasta };

        m.TotalClientes = await db.Scalar<int>("SELECT COUNT(*) FROM dbo.Cliente WHERE Activo = 1");
        m.ClientesNuevos = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.Cliente WHERE FechaRegistro >= @desde AND FechaRegistro < @hasta", Rango(desde, hastaExclusivo));

        m.MembresiasActivas = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.MembresiaCliente mc INNER JOIN dbo.EstadoMembresia em ON em.EstadoMembresiaId = mc.EstadoMembresiaId WHERE em.Codigo = 'ACTIVA' AND mc.FechaInicio < @hasta AND mc.FechaVencimiento >= @desde", Rango(desde, hastaExclusivo));
        m.MembresiasVencidas = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.MembresiaCliente mc INNER JOIN dbo.EstadoMembresia em ON em.EstadoMembresiaId = mc.EstadoMembresiaId WHERE mc.FechaVencimiento < CONVERT(date, GETDATE()) AND mc.FechaVencimiento >= @desde AND mc.FechaVencimiento < @hasta", Rango(desde, hastaExclusivo));
        m.MembresiasPendientes = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.MembresiaCliente mc INNER JOIN dbo.EstadoMembresia em ON em.EstadoMembresiaId = mc.EstadoMembresiaId WHERE em.Codigo = 'PENDIENTE' AND mc.FechaInicio < @hasta AND mc.FechaInicio >= @desde", Rango(desde, hastaExclusivo));

        // Los pagos se cuentan desde Pago una sola vez; no se suman los importes de PagoFactura para evitar duplicados.
        m.IngresosConfirmados = await db.Scalar<decimal>(@"SELECT COALESCE(SUM(p.Monto), 0) FROM dbo.Pago p INNER JOIN dbo.EstadoPago ep ON ep.EstadoPagoId = p.EstadoPagoId WHERE ep.Codigo = 'CONFIRMADO' AND p.FechaPago >= @desde AND p.FechaPago < @hasta", Rango(desde, hastaExclusivo));
        m.PagosConfirmados = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.Pago p INNER JOIN dbo.EstadoPago ep ON ep.EstadoPagoId = p.EstadoPagoId WHERE ep.Codigo = 'CONFIRMADO' AND p.FechaPago >= @desde AND p.FechaPago < @hasta", Rango(desde, hastaExclusivo));

        m.Inscripciones = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.InscripcionActividad WHERE FechaInscripcion >= @desde AND FechaInscripcion < @hasta", Rango(desde, hastaExclusivo));
        m.ConsultasRecibidas = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.Consulta WHERE FechaCreacion >= @desde AND FechaCreacion < @hasta", Rango(desde, hastaExclusivo));
        m.ConsultasPendientes = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.Consulta c INNER JOIN dbo.EstadoConsulta ec ON ec.EstadoConsultaId = c.EstadoConsultaId WHERE ec.EsEstadoFinal = 0 AND c.FechaCreacion >= @desde AND c.FechaCreacion < @hasta", Rango(desde, hastaExclusivo));
        m.Citas = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.Cita WHERE FechaHoraInicio >= @desde AND FechaHoraInicio < @hasta", Rango(desde, hastaExclusivo));
        m.EvaluacionesFisicas = await db.Scalar<int>(@"SELECT COUNT(*) FROM dbo.RegistroProgresoFisico WHERE FechaRegistro >= @desde AND FechaRegistro < @hasta", Rango(desde, hastaExclusivo));

        m.IngresosPorMes = await db.List(@"
            SELECT CONVERT(char(7), p.FechaPago, 126) AS Mes, SUM(p.Monto) AS Total
            FROM dbo.Pago p
            INNER JOIN dbo.EstadoPago ep ON ep.EstadoPagoId = p.EstadoPagoId
            WHERE ep.Codigo = 'CONFIRMADO' AND p.FechaPago >= @desde AND p.FechaPago < @hasta
            GROUP BY CONVERT(char(7), p.FechaPago, 126)
            ORDER BY Mes",
            r => new ReporteMensualViewModel { Mes = Sprint3Db.S(r, "Mes"), Total = Sprint3Db.D(r, "Total") }, Rango(desde, hastaExclusivo));

        return m;
    }

    [HttpGet]
    public async Task<IActionResult> ExportarReporteExcel(DateTime fechaDesde, DateTime fechaHasta)
    {
        if (fechaDesde == default || fechaHasta == default || fechaDesde.Date > fechaHasta.Date)
            return BadRequest("El rango de fechas no es válido.");

        var modelo = await ObtenerReporteAsync(fechaDesde.Date, fechaHasta.Date);
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Resumen operativo");
        hoja.Cell(1, 1).Value = "Reporte operativo WellnessHub";
        hoja.Range(1, 1, 1, 3).Merge().Style.Font.SetBold().Font.SetFontSize(16);
        hoja.Cell(2, 1).Value = "Desde"; hoja.Cell(2, 2).Value = modelo.FechaDesde;
        hoja.Cell(3, 1).Value = "Hasta"; hoja.Cell(3, 2).Value = modelo.FechaHasta;
        hoja.Cell(5, 1).Value = "Indicador"; hoja.Cell(5, 2).Value = "Resultado";
        var filas = new (string Nombre, object Valor)[]
        {
            ("Clientes activos", modelo.TotalClientes), ("Clientes nuevos en el período", modelo.ClientesNuevos),
            ("Membresías activas en el período", modelo.MembresiasActivas), ("Membresías vencidas en el período", modelo.MembresiasVencidas),
            ("Membresías pendientes en el período", modelo.MembresiasPendientes), ("Ingresos confirmados", modelo.IngresosConfirmados),
            ("Pagos confirmados", modelo.PagosConfirmados), ("Inscripciones", modelo.Inscripciones),
            ("Consultas recibidas", modelo.ConsultasRecibidas), ("Consultas pendientes", modelo.ConsultasPendientes),
            ("Citas", modelo.Citas), ("Evaluaciones físicas", modelo.EvaluacionesFisicas)
        };
        var fila = 6;
        foreach (var item in filas) { hoja.Cell(fila, 1).Value = item.Nombre; if (item.Valor is int entero) hoja.Cell(fila, 2).Value = entero; else if (item.Valor is decimal importe) hoja.Cell(fila, 2).Value = importe; fila++; }
        var detalle = libro.Worksheets.Add("Ingresos por mes");
        detalle.Cell(1, 1).Value = "Mes"; detalle.Cell(1, 2).Value = "Ingresos confirmados";
        for (var i = 0; i < modelo.IngresosPorMes.Count; i++) { detalle.Cell(i + 2, 1).Value = modelo.IngresosPorMes[i].Mes; detalle.Cell(i + 2, 2).Value = modelo.IngresosPorMes[i].Total; }
        foreach (var ws in libro.Worksheets) { ws.Row(1).Style.Font.Bold = true; ws.Columns().AdjustToContents(); ws.SheetView.FreezeRows(1); }
        using var stream = new MemoryStream();
        libro.SaveAs(stream);
        var nombre = $"ReporteOperativo_{fechaDesde:yyyyMMdd}_{fechaHasta:yyyyMMdd}.xlsx";
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombre);
    }
}
