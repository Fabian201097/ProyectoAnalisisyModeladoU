namespace ProyectoAnalisisyModelado.Services;

public class PagoSandboxService
{
    public ResultadoPagoSandbox ProcesarPago(
        decimal monto,
        string tarjetaPrueba)
    {
        var referencia = $"WHP-{Guid.NewGuid():N}".ToUpperInvariant();

        if (monto <= 0)
        {
            return new ResultadoPagoSandbox
            {
                Aprobado = false,
                Referencia = referencia,
                Mensaje = "El monto del pago no es válido."
            };
        }

        return tarjetaPrueba switch
        {
            "APROBADA" => new ResultadoPagoSandbox
            {
                Aprobado = true,
                Referencia = referencia,
                Mensaje = "Pago aprobado correctamente."
            },

            "RECHAZADA" => new ResultadoPagoSandbox
            {
                Aprobado = false,
                Referencia = referencia,
                Mensaje = "Pago rechazado por fondos insuficientes."
            },

            _ => new ResultadoPagoSandbox
            {
                Aprobado = false,
                Referencia = referencia,
                Mensaje = "Tarjeta de prueba no válida."
            }
        };
    }
}

public class ResultadoPagoSandbox
{
    public bool Aprobado { get; set; }

    public string Referencia { get; set; } = "";

    public string Mensaje { get; set; } = "";
}