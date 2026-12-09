using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Services;

public class FacturaPdfService
{
    private const string VerdeOscuro = "#0B292C";
    private const string VerdeMedio = "#105957";
    private const string VerdeClaro = "#EDF5F0";

    private static string Moneda(decimal monto)
    {
        return "₡" + monto.ToString(
            "N2", CultureInfo.GetCultureInfo("es-CR"));
    }

    public byte[] Generar(FacturaPdfViewModel factura)
    {
        return Document.Create(documento =>
        {
            documento.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);
                pagina.Margin(35);
                pagina.PageColor(Colors.White);

                pagina.DefaultTextStyle(x => x.FontSize(11));

                // ENCABEZADO

                pagina.Header().Column(columna =>
                {
                    columna.Item().Row(fila =>
                    {
                        fila.RelativeItem().Column(empresa =>
                        {
                            empresa.Item().Text("Wellness Hub")
                                .FontSize(26)
                                .Bold()
                                .FontColor(VerdeOscuro);

                            empresa.Item()
                                .Text("Centro de bienestar integral")
                                .FontColor(Colors.Grey.Darken1);
                        });

                        fila.RelativeItem()
                            .AlignRight()
                            .Column(datos =>
                            {
                                datos.Item().Text("FACTURA")
                                    .FontSize(20)
                                    .Bold()
                                    .FontColor(VerdeMedio);

                                datos.Item().Text(
                                    $"FAC-{factura.NumeroFactura:D6}");

                                datos.Item().Text(
                                    factura.FechaEmision
                                        .ToString("dd/MM/yyyy"));
                            });
                    });

                    columna.Item()
                        .PaddingVertical(15)
                        .LineHorizontal(2)
                        .LineColor(VerdeMedio);
                });

                // CONTENIDO

                pagina.Content().PaddingVertical(15).Column(columna =>
                {
                    columna.Spacing(15);

                    // DATOS DEL CLIENTE Y PAGO

                    columna.Item().Row(fila =>
                    {
                        fila.RelativeItem().Column(cliente =>
                        {
                            cliente.Item().Text("FACTURADO A")
                                .Bold()
                                .FontColor(VerdeMedio);

                            cliente.Item()
                                .Text(factura.NombreCliente);

                            cliente.Item()
                                .Text($"Cliente #{factura.ClienteId}");
                        });

                        fila.RelativeItem().Column(pago =>
                        {
                            pago.Item().Text("INFORMACIÓN DE PAGO")
                                .Bold()
                                .FontColor(VerdeMedio);

                            pago.Item().Text(factura.MetodoPago);

                            pago.Item().Text(
                                factura.Pagada
                                    ? "Pago confirmado"
                                    : factura.Estado);

                            pago.Item().Text(
                                $"Referencia: {factura.ReferenciaPago}")
                                .FontSize(9);
                        });
                    });

                    // DETALLE DE FACTURA

                    columna.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(columnas =>
                        {
                            columnas.RelativeColumn(3);
                            columnas.RelativeColumn(1);
                            columnas.RelativeColumn(2);
                            columnas.RelativeColumn(2);
                        });

                        tabla.Header(encabezado =>
                        {
                            encabezado.Cell()
                                .Background(VerdeOscuro)
                                .Padding(8)
                                .Text("Descripción")
                                .FontColor(Colors.White)
                                .Bold();

                            encabezado.Cell()
                                .Background(VerdeOscuro)
                                .Padding(8)
                                .Text("Cant.")
                                .FontColor(Colors.White)
                                .Bold();

                            encabezado.Cell()
                                .Background(VerdeOscuro)
                                .Padding(8)
                                .AlignRight()
                                .Text("Precio")
                                .FontColor(Colors.White)
                                .Bold();

                            encabezado.Cell()
                                .Background(VerdeOscuro)
                                .Padding(8)
                                .AlignRight()
                                .Text("Total")
                                .FontColor(Colors.White)
                                .Bold();
                        });

                        foreach (var detalle in factura.Detalles)
                        {
                            tabla.Cell()
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(8)
                                .Text(detalle.Descripcion);

                            tabla.Cell()
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(8)
                                .Text(detalle.Cantidad.ToString("0.##"));

                            tabla.Cell()
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(8)
                                .AlignRight()
                                .Text(Moneda(detalle.PrecioUnitario));

                            tabla.Cell()
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(8)
                                .AlignRight()
                                .Text(Moneda(detalle.Total));
                        }
                    });

                    // TOTALES

                    columna.Item().AlignRight().Width(250)
                        .Column(totales =>
                        {
                            totales.Spacing(7);

                            totales.Item().Row(fila =>
                            {
                                fila.RelativeItem().Text("Subtotal");

                                fila.RelativeItem().AlignRight()
                                    .Text(Moneda(factura.Subtotal));
                            });

                            totales.Item().Row(fila =>
                            {
                                fila.RelativeItem().Text("Descuento");

                                fila.RelativeItem().AlignRight()
                                    .Text(Moneda(factura.Descuento));
                            });

                            totales.Item().Row(fila =>
                            {
                                fila.RelativeItem().Text("Impuestos");

                                fila.RelativeItem().AlignRight()
                                    .Text(Moneda(factura.Impuesto));
                            });

                            totales.Item().LineHorizontal(1)
                                .LineColor(VerdeMedio);

                            totales.Item().Background(VerdeClaro)
                                .Padding(10).Row(fila =>
                                {
                                    fila.RelativeItem().Text("TOTAL")
                                        .Bold();

                                    fila.RelativeItem().AlignRight()
                                        .Text(Moneda(factura.Total))
                                        .FontSize(16)
                                        .Bold()
                                        .FontColor(VerdeMedio);
                                });

                            totales.Item().Row(fila =>
                            {
                                fila.RelativeItem().Text("Monto pagado");

                                fila.RelativeItem().AlignRight()
                                    .Text(Moneda(factura.MontoPagado));
                            });
                        });

                    // VIGENCIA DE MEMBRESÍA

                    if (factura.FechaInicio.HasValue &&
                        factura.FechaVencimiento.HasValue)
                    {
                        columna.Item()
                            .Background(VerdeClaro)
                            .Padding(15)
                            .Column(vigencia =>
                            {
                                vigencia.Item()
                                    .Text("Vigencia de la membresía")
                                    .Bold()
                                    .FontColor(VerdeMedio);

                                vigencia.Item().Text(
                                    $"Inicio: {factura.FechaInicio:dd/MM/yyyy}");

                                vigencia.Item().Text(
                                    $"Vencimiento: {factura.FechaVencimiento:dd/MM/yyyy}");
                            });
                    }
                });

                // PIE DE PÁGINA

                pagina.Footer().Column(pie =>
                {
                    pie.Spacing(5);

                    pie.Item().LineHorizontal(1)
                        .LineColor(VerdeMedio);

                    pie.Item().AlignCenter()
                        .Text("¡Gracias por ser parte de WellnessHub!")
                        .Bold()
                        .FontColor(VerdeMedio);

                    pie.Item().AlignCenter()
                        .Text("Comprobante interno - Proyecto académico")
                        .FontSize(9);

                    pie.Item().AlignCenter()
                        .Text("Documento sin validez fiscal.")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);

                    pie.Item().AlignCenter().Text(texto =>
                    {
                        texto.Span("Página ");
                        texto.CurrentPageNumber();
                        texto.Span(" de ");
                        texto.TotalPages();
                    });
                });
            });
        }).GeneratePdf();
    }
}