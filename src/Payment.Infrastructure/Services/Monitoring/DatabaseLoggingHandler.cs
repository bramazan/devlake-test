using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Services.Monitoring;

public class DatabaseLoggingHandler : DelegatingHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly string _bankCode;

    public DatabaseLoggingHandler(IServiceProvider serviceProvider, string bankCode)
    {
        _serviceProvider = serviceProvider;
        _bankCode = bankCode;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = request.Headers.Contains("X-Correlation-Id") 
            ? request.Headers.GetValues("X-Correlation-Id").FirstOrDefault() 
            : Guid.NewGuid().ToString();

        // Capture Request
        string requestBody = "";
        if (request.Content != null)
        {
            requestBody = await request.Content.ReadAsStringAsync(cancellationToken);
        }

        Guid? transactionId = null;

        // Try Header first (Most reliable)
        if (request.Headers.TryGetValues("X-Transaction-Id", out var headerValues) && 
            Guid.TryParse(headerValues.FirstOrDefault(), out var txIdHeader))
        {
            transactionId = txIdHeader;
        }

#if NET6_0_OR_GREATER
        // Fallback to Options
        if (transactionId == null && request.Options.TryGetValue(HttpLogContext.TransactionIdKey, out var txId))
        {
            transactionId = txId;
        }
#endif

        var apiLog = new ApiLog(
            ApiDirection.OUTBOUND,
            request.RequestUri?.ToString() ?? "",
            Enum.TryParse<ApiHttpMethod>(request.Method.Method, true, out var method) ? method : ApiHttpMethod.POST,
            transactionId,
            correlationId,
            _bankCode
        );

        apiLog.SetRequestBody(MaskSensitiveData(requestBody));

        HttpResponseMessage response = null!;
        try
        {
            response = await base.SendAsync(request, cancellationToken);
            
            // Capture Response
            string responseBody = "";
            if (response.Content != null)
            {
                responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            }

            apiLog.SetResponse(
                MaskSensitiveData(responseBody), 
                (short)response.StatusCode, 
                (int)stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            apiLog.SetResponse(
                $"Exception: {ex.Message}", 
                500, 
                (int)stopwatch.ElapsedMilliseconds);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            // Save to DB in a new scope to avoid concurrency issues or blocking
            // Using a background task or fire-and-forget might be better for perf, but here we do synchronous save for reliability in dev
            try 
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
                
                // We need to attach/add the log
                // Since IAppDbContext exposes generic Sets or we cast to ApplicationDbContext
                // Let's assume ApplicationDbContext is usable or IAppDbContext has Set<ApiLog>()
                if (dbContext is Payment.Infrastructure.Persistence.ApplicationDbContext concreteContext)
                {
                    concreteContext.ApiLogs.Add(apiLog);
                    await concreteContext.SaveChangesAsync(CancellationToken.None);
                }
            }
            catch (Exception)
            {
                // Fallback logging? Console.WriteLine("Failed to save ApiLog");
            }
        }

        return response;
    }

    private string MaskSensitiveData(string content)
    {
        if (string.IsNullOrEmpty(content)) return content;
        
        // Simple regex masking for demo purposes
        // In production, use more robust JSON parsing and masking
        var masked = content;
        
        // Mask Credit Card Numbers (approximate)
        masked = System.Text.RegularExpressions.Regex.Replace(masked, 
            @"(4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14})", 
            m => m.Value.Substring(0, 6) + "******" + m.Value.Substring(m.Value.Length - 4));
            
        // Mask CVV
        masked = System.Text.RegularExpressions.Regex.Replace(masked, 
            @"""(cvv|cvc|cvv2|securityCode)""\s*:\s*""\d{3,4}""", 
            @"""$1"":""***""");
            
        // Mask Passwords
        masked = System.Text.RegularExpressions.Regex.Replace(masked, 
            @"""(password|pass|secret)""\s*:\s*""[^""]+""", 
            @"""$1"":""******""");

        return masked;
    }
}
