using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Payment.Domain.Common;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services.Ledger;

public class FormanceLedgerClient : ILedgerClient
{
    private readonly HttpClient _httpClient;
    private readonly LedgerOptions _options;

    public FormanceLedgerClient(HttpClient httpClient, IOptions<LedgerOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        
        if (!string.IsNullOrEmpty(_options.BaseUrl))
        {
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
    }

    public async Task<Result<string>> CreateTransactionAsync(string ledgerName, object transaction)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"/v1/{ledgerName}/transactions", transaction);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<FormanceTransactionResponse>();
                return Result<string>.Success(result?.Data?.First()?.Txid.ToString() ?? string.Empty);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<string>.Failure("LEDGER_ERROR", $"Formance returned error: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure("SYSTEM_ERROR", $"Failed to call Formance: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CheckHealthAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/_health");
            return Result<bool>.Success(response.IsSuccessStatusCode);
        }
        catch
        {
            return Result<bool>.Success(false);
        }
    }

    private class FormanceTransactionResponse
    {
        public List<FormanceTransactionData> Data { get; set; } = new();
    }

    private class FormanceTransactionData
    {
        public long Txid { get; set; }
    }
}
