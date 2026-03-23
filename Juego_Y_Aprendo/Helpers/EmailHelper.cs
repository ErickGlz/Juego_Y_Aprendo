using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

public class EmailHelper
{
    private SmtpClient _client = null!;
    private string _fromEmail = null!;
    private string _fromName = null!;

    public bool PuedeEnviar { get; private set; } = false;

    public EmailHelper(IConfiguration configuration)
    {
        var emailConfig = configuration.GetSection("EmailSettings");
        if (IsValidConfiguration(emailConfig))
        {
            InitializeSmtpClient(emailConfig);
        }
    }

    public EmailHelper(IConfiguration configuration, string sectionName)
    {
        var emailConfig = configuration.GetSection(sectionName);
        if (IsValidConfiguration(emailConfig))
        {
            InitializeSmtpClient(emailConfig);
        }
    }

    private bool IsValidConfiguration(IConfigurationSection emailConfig)
    {
        return !string.IsNullOrWhiteSpace(emailConfig["Server"]) &&
               !string.IsNullOrWhiteSpace(emailConfig["Username"]) &&
               !string.IsNullOrWhiteSpace(emailConfig["Password"]) &&
               int.TryParse(emailConfig["Port"], out _) &&
               bool.TryParse(emailConfig["EnableSsl"], out _);
    }

    private void InitializeSmtpClient(IConfigurationSection emailConfig)
    {
        try
        {
            var credential = new NetworkCredential(
                emailConfig["Username"],
                emailConfig["Password"]
            );

            _client = new SmtpClient(emailConfig["Server"])
            {
                Port = int.Parse(emailConfig["Port"]),
                EnableSsl = false, 
                UseDefaultCredentials = false,
                Credentials = credential,
                Timeout = 30000,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            
            _client.TargetName = $"STARTTLS/{emailConfig["Server"]}";

            _fromEmail = emailConfig["FromEmail"];
            _fromName = emailConfig["FromName"] ?? "Sistema";
            PuedeEnviar = true;
        }
        catch (Exception ex)
        {
            PuedeEnviar = false;
            throw new InvalidOperationException("Error inicializando el cliente SMTP", ex);
        }
    }

    public void EnviarEmail(string destinatario, string asunto, string mensaje, bool esHtml = true)
    {
        ValidarConfiguracion();
        if (string.IsNullOrWhiteSpace(destinatario))
            throw new ArgumentException("El destinatario no puede estar vacío", nameof(destinatario));

        using var mail = new MailMessage();
        mail.From = new MailAddress(_fromEmail, _fromName);
        mail.Subject = asunto;
        mail.IsBodyHtml = esHtml;
        mail.Body = mensaje;
        mail.To.Add(destinatario);

        Enviar(mail);
    }

    public void EnviarEmail(List<string> destinatarios, string asunto, string mensaje, bool esHtml = true)
    {
        ValidarConfiguracion();
        if (destinatarios == null || !destinatarios.Any())
            throw new ArgumentException("Debe especificar al menos un destinatario", nameof(destinatarios));

        using var mail = new MailMessage();
        mail.From = new MailAddress(_fromEmail, _fromName);
        mail.Subject = asunto;
        mail.IsBodyHtml = esHtml;
        mail.Body = mensaje;

        foreach (var destinatario in destinatarios)
        {
            if (!string.IsNullOrWhiteSpace(destinatario))
                mail.To.Add(destinatario);
        }

        Enviar(mail);
    }

    public void EnviarEmailConAdjunto(string destinatario, string asunto, string mensaje,
                                    string rutaAdjunto, bool esHtml = true)
    {
        ValidarConfiguracion();
        if (string.IsNullOrWhiteSpace(destinatario))
            throw new ArgumentException("El destinatario no puede estar vacío", nameof(destinatario));

        if (!File.Exists(rutaAdjunto))
            throw new FileNotFoundException($"El archivo adjunto no existe: {rutaAdjunto}");

        using var mail = new MailMessage();
        mail.From = new MailAddress(_fromEmail, _fromName);
        mail.Subject = asunto;
        mail.IsBodyHtml = esHtml;
        mail.Body = mensaje;
        mail.To.Add(destinatario);

        var attachment = new Attachment(rutaAdjunto);
        mail.Attachments.Add(attachment);

        Enviar(mail);
    }

    private void Enviar(MailMessage mail)
    {
        try
        {
            _client.Send(mail);
        }
        catch (SmtpException ex)
        {
            throw new InvalidOperationException($"Error enviando email: {ex.Message}", ex);
        }
    }

    public async Task EnviarEmailAsync(string destinatario, string asunto, string mensaje, bool esHtml = true)
    {
        ValidarConfiguracion();
        if (string.IsNullOrWhiteSpace(destinatario))
            throw new ArgumentException("El destinatario no puede estar vacío", nameof(destinatario));

        using var mail = new MailMessage();
        mail.From = new MailAddress(_fromEmail, _fromName);
        mail.Subject = asunto;
        mail.IsBodyHtml = esHtml;
        mail.Body = mensaje;
        mail.To.Add(destinatario);

        await EnviarAsync(mail);
    }

    private async Task EnviarAsync(MailMessage mail)
    {
        try
        {
            await _client.SendMailAsync(mail);
        }
        catch (SmtpException ex)
        {
            throw new InvalidOperationException($"Error enviando email: {ex.Message}", ex);
        }
    }

    private void ValidarConfiguracion()
    {
        if (!PuedeEnviar)
            throw new InvalidOperationException("No se han configurado las opciones de envío de correo");
    }
}
