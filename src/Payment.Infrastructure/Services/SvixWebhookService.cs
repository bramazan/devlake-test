using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Domain.Interfaces;
using Svix;

namespace Payment.Infrastructure.Services;



public class SvixWebhookService : IWebhookService
{
    private readonly SvixClient _svixClient;
    private readonly ILogger<SvixWebhookService> _logger;

    public SvixWebhookService(IOptions<AppSvixOptions> options, ILogger<SvixWebhookService> logger)
    {
        _logger = logger;
        // Basic validation
        if (string.IsNullOrEmpty(options.Value.ApiKey))
        {
            _logger.LogWarning("Svix API Key is missing. Webhooks will fail.");
        }
        
        _svixClient = new SvixClient(options.Value.ApiKey, new SvixOptions(options.Value.Url));
    }

    public async Task SendWebhookAsync(string eventType, string payload, string merchantId)
    {
        try
        {
            // In a real scenario, we would map merchantId to a Svix AppId
            // For now, we assume merchantId is the AppId or we use a fixed AppId for testing
            // Or create the App on the fly.
            // Simplified: Sending to a specific App ID.
            
            // Note: Svix requires an App ID and an Event Type.
            // Payload must be a valid JSON object (Dictionary or Object).
            // We'll parse the payload string to object since Svix SDK expects object.
            
            var payloadObject = System.Text.Json.JsonSerializer.Deserialize<object>(payload);

            if (payloadObject == null)
            {
                _logger.LogError("Invalid webhook payload JSON");
                return;
            }

            var messageCreate = new Svix.Models.MessageIn
            {
                EventType = eventType,
                Payload = payloadObject,
                // AppId logic: Assuming we have an App per merchant.
                // If not, we might need to handle this.
            };

            // _svixClient.Message.Create(appId: merchantId, messageCreate);
            // Since this is async method, but Svix SDK might be synchronous or async.
            // The available Svix/C# SDK usually has async methods.
            
            await _svixClient.Message.CreateAsync(merchantId, messageCreate);
            
            _logger.LogInformation("Webhook sent via Svix. AppId: {MerchantId}, Event: {EventType}", merchantId, eventType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send webhook via Svix");
            throw; // Re-throw to let the caller (Worker) handle retry/failure logic.
        }
    }
}
