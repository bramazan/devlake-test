using System.Threading.Tasks;

namespace Payment.Domain.Interfaces;

public interface IWebhookService
{
    Task SendWebhookAsync(string eventType, string payload, string merchantId);
}
