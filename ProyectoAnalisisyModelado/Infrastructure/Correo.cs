using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace ProyectoAnalisisyModelado.Infrastructure;

// SCRUM-9: envío de correos (enlace para restablecer la contraseña).
public interface ICorreoSender
{
	Task EnviarAsync(string destino, string asunto, string cuerpoHtml);
}

// Se llena desde la sección "Correo" de appsettings / user-secrets.
public class CorreoOptions
{
	public string Host { get; set; } = string.Empty;
	public int Puerto { get; set; } = 587;
	public string Usuario { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
	public string Remitente { get; set; } = string.Empty;
	public bool UsarSsl { get; set; } = true;
}

public class SmtpCorreoSender : ICorreoSender
{
	private readonly CorreoOptions _opciones;
	private readonly IHostEnvironment _entorno;
	private readonly ILogger<SmtpCorreoSender> _logger;

	public SmtpCorreoSender(
		IOptions<CorreoOptions> opciones,
		IHostEnvironment entorno,
		ILogger<SmtpCorreoSender> logger)
	{
		_opciones = opciones.Value;
		_entorno = entorno;
		_logger = logger;
	}

	public async Task EnviarAsync(string destino, string asunto, string cuerpoHtml)
	{
		if (string.IsNullOrWhiteSpace(_opciones.Host))
		{
			// Sin SMTP configurado, en desarrollo el correo se muestra en la consola
			// para poder probar el flujo completo. En producción se considera un error.
			if (_entorno.IsDevelopment())
			{
				// Se extrae el enlace del HTML y se escribe solo, en su propia línea:
				// copiar el correo completo arrastraba etiquetas HTML y dañaba el token.
				var href = System.Text.RegularExpressions.Regex.Match(cuerpoHtml, "href=\"([^\"]+)\"").Groups[1].Value;
				_logger.LogWarning("SMTP no configurado. Correo para {Destino} - {Asunto}", destino, asunto);
				_logger.LogWarning("ENLACE (copia solo desde https hasta el final): {Enlace}",
					System.Net.WebUtility.HtmlDecode(href));
				return;
			}

			throw new InvalidOperationException(
				"El envío de correo no está configurado (sección 'Correo').");
		}

		using var mensaje = new MailMessage
		{
			From = new MailAddress(
				string.IsNullOrWhiteSpace(_opciones.Remitente) ? _opciones.Usuario : _opciones.Remitente,
				"Wellness Hub"),
			Subject = asunto,
			Body = cuerpoHtml,
			IsBodyHtml = true
		};
		mensaje.To.Add(destino);

		using var cliente = new SmtpClient(_opciones.Host, _opciones.Puerto)
		{
			EnableSsl = _opciones.UsarSsl,
			Credentials = new NetworkCredential(_opciones.Usuario, _opciones.Password)
		};

		await cliente.SendMailAsync(mensaje);
	}
}