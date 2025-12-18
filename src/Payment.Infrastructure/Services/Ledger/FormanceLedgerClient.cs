using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Payment.Domain.Common;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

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

    public async Task<Result<List<LedgerTransactionSummary>>> GetTransactionsAsync(
        string ledgerName,
        DateOnly from,
        DateOnly to,
        int pageSize = 100,
        string? cursor = null)
    {
        try
        {
            var allTransactions = new List<LedgerTransactionSummary>();
            string? currentCursor = cursor;
            
            do
            {
                var url = $"/v1/{ledgerName}/transactions?pageSize={pageSize}";
                
                // Add date filter using Formance query syntax
                var fromTimestamp = from.ToDateTime(TimeOnly.MinValue).ToString("O");
                var toTimestamp = to.ToDateTime(TimeOnly.MaxValue).ToString("O");
                url += $"&startTime={Uri.EscapeDataString(fromTimestamp)}&endTime={Uri.EscapeDataString(toTimestamp)}";
                
                if (!string.IsNullOrEmpty(currentCursor))
                {
                    url += $"&cursor={Uri.EscapeDataString(currentCursor)}";
                }

                var response = await _httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<List<LedgerTransactionSummary>>.Failure(
                        "LEDGER_ERROR", 
                        $"Formance returned error: {response.StatusCode} - {errorContent}");
                }

                var result = await response.Content.ReadFromJsonAsync<FormanceTransactionsListResponse>();
                
                if (result?.Cursor?.Data != null)
                {
                    foreach (var tx in result.Cursor.Data)
                    {
                        var metadata = tx.Metadata ?? new Dictionary<string, string>();
                        var summary = new LedgerTransactionSummary(
                            TxId: tx.Txid.ToString(),
                            AmountInCents: tx.Postings?.FirstOrDefault()?.Amount ?? 0,
                            Asset: tx.Postings?.FirstOrDefault()?.Asset ?? "TRY",
                            Metadata: metadata,
                            Timestamp: tx.Timestamp);
                        
                        allTransactions.Add(summary);
                    }
                    
                    currentCursor = result.Cursor.HasMore ? result.Cursor.Next : null;
                }
                else
                {
                    currentCursor = null;
                }
                
            } while (!string.IsNullOrEmpty(currentCursor));

            return Result<List<LedgerTransactionSummary>>.Success(allTransactions);
        }
        catch (Exception ex)
        {
            return Result<List<LedgerTransactionSummary>>.Failure(
                "SYSTEM_ERROR", 
                $"Failed to query Formance transactions: {ex.Message}");
        }
    }

    // Response models for CreateTransaction
    private class FormanceTransactionResponse
    {
        public List<FormanceTransactionData> Data { get; set; } = new();
    }

    private class FormanceTransactionData
    {
        public long Txid { get; set; }
    }
    
    // Response models for GetTransactions
    private class FormanceTransactionsListResponse
    {
        public FormanceCursor? Cursor { get; set; }
    }
    
    private class FormanceCursor
    {
        public List<FormanceTransactionDetail>? Data { get; set; }
        public bool HasMore { get; set; }
        public string? Next { get; set; }
    }
    
    private class FormanceTransactionDetail
    {
        public long Txid { get; set; }
        public DateTime Timestamp { get; set; }
        public List<FormancePosting>? Postings { get; set; }
        public Dictionary<string, string>? Metadata { get; set; }
    }
    
    private class FormancePosting
    {
        public string? Source { get; set; }
        public string? Destination { get; set; }
        public long Amount { get; set; }
        public string? Asset { get; set; }
    }
}

