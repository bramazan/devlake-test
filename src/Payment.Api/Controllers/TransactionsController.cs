using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Transactions.Queries;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Enums;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IQueryService _queryService;

    public TransactionsController(IMediator mediator, IQueryService queryService)
    {
        _mediator = mediator;
        _queryService = queryService;
    }

    /// <summary>
    /// İşlemleri listele (filtreli)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTransactions([FromQuery] GetTransactionsQuery query)
    {
        var result = await _mediator.Send(query);

        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        return BadRequest(result.ErrorMessage);
    }
    
    /// <summary>
    /// Bankadan işlem durumunu sorgula (Order Inquiry)
    /// </summary>
    /// <param name="id">Transaction ID</param>
    /// <returns>Bankadan alınan güncel işlem durumu</returns>
    [HttpGet("{id:guid}/status")]
    [ProducesResponseType(typeof(Payment.Contract.V1.Transactions.QueryTransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTransactionStatus(Guid id, CancellationToken ct)
    {
        var result = await _queryService.QueryTransactionAsync(id, ct);
        
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        
        return result.ErrorCategory switch
        {
            ErrorCategories.NotFound => NotFound(new ProblemDetails
            {
                Title = "Transaction not found",
                Detail = result.Error,
                Status = StatusCodes.Status404NotFound
            }),
            ErrorCategories.ConnectorError => StatusCode(StatusCodes.Status502BadGateway, new ProblemDetails
            {
                Title = "Bank query failed",
                Detail = result.Error,
                Status = StatusCodes.Status502BadGateway
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Query failed",
                Detail = result.Error,
                Status = StatusCodes.Status500InternalServerError
            })
        };
    }
}

