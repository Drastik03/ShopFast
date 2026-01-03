using Microsoft.Extensions.Configuration;
using ShopFast.Application.Contracts.Notification;
using System.Net;
using System.Net.Mail;

namespace ShopFast.Infrastructure.Notifications
{
    public class NotificationService : INotificationEmail
    {
        private readonly IConfiguration _configuration;

        public NotificationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //Para correo de confirmacion
        public async Task SendEmail(string to, string subject, string body)
        {
            var port = _configuration["SmtpSettings:Port"];
            var server = _configuration["SmtpSettings:Server"];
            var user = _configuration["SmtpSettings:Username"];
            var password = _configuration["SmtpSettings:Password"];

            using var smtpClient = new SmtpClient()
            {
                Host = server!,
                Port = Convert.ToInt16(port),
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(user, password)
            };

            var fromAddress = new MailAddress(user!, "ShopFast Notificaciones");

            if (!MailAddress.TryCreate(to, out _))
                throw new ArgumentException($"El correo destinatario no es válido: {to}");

            using var message = new MailMessage(fromAddress, new MailAddress(to))
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            await smtpClient.SendMailAsync(message);
        }

        public async Task SendEmailConfirmation(string id, string email, string token)
        {
            var htmlBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eaeaea; border-radius: 10px; background-color: #f9f9f9;'>
                <h2 style='color: #2CA8FF; text-align: center;'>👋 Estimad@ usuario</h2>

                <p style='font-size: 16px; color: #333;'>
                    Gracias por registrarse en <strong>ShopFast</strong>. Por favor, confirme su correo electrónico haciendo clic en el siguiente botón:
                </p>

                <div style='text-align: center; margin: 30px 0;'>
                    <a href='https://shopfast.com/confirm?email={email}&token={token}'
                       style='background-color: #2CA8FF; color: white; padding: 12px 25px; text-decoration: none;
                              font-size: 16px; border-radius: 8px; display: inline-block;'>
                         Confirmar mi correo
                    </a>
                </div>

                <p style='font-size: 14px; color: #777;'>
                    Si no se registró en <strong>ShopFast</strong>, ignore este correo electrónico.
                </p>

                <hr style='border: none; border-top: 1px solid #eaeaea; margin: 20px 0;' />

                <p style='font-size: 14px; color: #555;'>
                    Saludos cordiales, <br />
                    <strong>El equipo de ShopFast 🚀</strong>
                </p>
            </div>
            ";
            await SendEmail(email, "Confirmación de correo electrónico - ShopFast", htmlBody);
        }

        public Task SendPasswordReset(string email, string token)
        {
            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eaeaea; border-radius: 10px; background-color: #f9f9f9;'>
                    <h2 style='color: #2CA8FF; text-align: center;'>🔒 Restablecimiento de contraseña</h2>

                    <p style='font-size: 16px; color: #333;'>
                        Hemos recibido una solicitud para restablecer la contraseña de su cuenta en <strong>ShopFast</strong>. Haga clic en el siguiente botón para proceder:
                    </p>
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='http://localhost:4200/auth/reset-password?email={email}&token={token.ToString()}'
                           style='background-color: #2CA8FF; color: white; padding: 12px 25px; text-decoration: none;
                                  font-size: 16px; border-radius: 8px; display: inline-block;'>
                             Restablecer mi contraseña
                        </a>
                    </div>
                    <p style='font-size: 14px; color: #777;'>
                        Si no solicitó este cambio, ignore este correo electrónico. Su contraseña permanecerá sin cambios.
                    </p>
                    <hr style='border: none; border-top: 1px solid #eaeaea; margin: 20px 0;' />
                    <p style='font-size: 14px; color: #555;'>
                        Saludos cordiales, <br />
                        <strong>El equipo de ShopFast 🚀</strong>
                    </p>
                </div>
            ";
            return SendEmail(email, "Restablecimiento de contraseña - ShopFast", htmlBody);
        }
    }
}