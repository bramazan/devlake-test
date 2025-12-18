namespace Payment.Application.Interfaces;

public interface ISlaService
{
    Task CheckSlaAsync(CancellationToken cancellationToken);
}
