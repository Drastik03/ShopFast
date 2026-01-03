using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Notification
{
    public interface INotificationEmail
    {
        Task SendEmail(string to, string subject, string body);
        Task SendEmailConfirmation(string userId, string email, string token);
        Task SendPasswordReset(string email, string token);
    }
}
