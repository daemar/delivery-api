using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Domain.Entities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Services
{
    public class SendEmailService : ISendEmailService
    {
        public EmailSettings _config { get; }
        public ILogger<SendEmailService> _logger { get; }

        public SendEmailService(IOptions<EmailSettings> config, ILogger<SendEmailService> logger)
        {
            _config = config.Value;
            _logger = logger;
        }
        public async Task SendAsync(MailRequest request)
        {
            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            try
            {
                // Configurar timeout y logging
                smtp.Timeout = 10000;
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                _logger.LogInformation("Conectando a SMTP...");

                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                _logger.LogInformation("Conectado exitosamente");

                // Verificar si el servidor soporta autenticación
                if (smtp.Capabilities.HasFlag(SmtpCapabilities.Authentication))
                {
                    _logger.LogInformation("Servidor soporta autenticación");

                    try
                    {
                        await smtp.AuthenticateAsync("demr130186@gmail.com", "jnbm bcwy gfwd ifoe");
                        _logger.LogInformation("Autenticación exitosa");
                    }
                    catch (AuthenticationException authEx)
                    {
                        _logger.LogError(authEx, "Error de autenticación - Verifica usuario/contraseña");
                        throw new Exception("Error de autenticación. ¿Usaste contraseña de aplicación?", authEx);
                    }
                }
                else
                {
                    throw new Exception("El servidor no soporta autenticación");
                }

                var email = new MimeMessage();
                email.Sender = MailboxAddress.Parse(request.From ?? "Food Delivery");
                email.To.Add(MailboxAddress.Parse(request.To));
                email.Subject = request.Subject;

                var builder = new BodyBuilder();
                builder.HtmlBody = request.Body;
                email.Body = builder.ToMessageBody();

                await smtp.SendAsync(email);
                _logger.LogInformation("Email enviado correctamente a {To}", request.To);
            }
            catch (SmtpCommandException smtpEx)
            {
                _logger.LogError(smtpEx, "Error SMTP: {Status} - {Message}", smtpEx.StatusCode, smtpEx.Message);
                throw new Exception($"Error SMTP: {smtpEx.StatusCode} - {smtpEx.Message}");
            }
            catch (SmtpProtocolException protoEx)
            {
                _logger.LogError(protoEx, "Error de protocolo SMTP: {Message}", protoEx.Message);
                throw new Exception($"Error de protocolo: {protoEx.Message}");
            }
            finally
            {
                if (smtp.IsConnected)
                {
                    await smtp.DisconnectAsync(true);
                }
            }
        }
    }
}
