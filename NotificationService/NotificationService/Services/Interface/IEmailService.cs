using NotificationService.Events.NotificationService.Events;
using NotificationService.Models;

namespace NotificationService.Services.Interface
{
    public interface IEmailService
    {
        Task SaveEmailLogAsync(EmailLog emailLog);
        Task SendEmailAsync(EmailLog emailLog, OrderPlacedEvent orderPlacedEvent);
    }
}
