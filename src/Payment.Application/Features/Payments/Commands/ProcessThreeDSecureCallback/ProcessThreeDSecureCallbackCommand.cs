using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.ProcessThreeDSecureCallback;

public class ProcessThreeDSecureCallbackCommand : IRequest<Result<ThreeDSecureCallbackResult>>
{
    public string SessionId { get; }
    public string? MD { get; }
    public string? PaRes { get; }
    public string? MdStatus { get; }
    public string? Xid { get; }
    public string? Cavv { get; }
    public string? Eci { get; }
    public string? Hash { get; }

    public ProcessThreeDSecureCallbackCommand(string sessionId, dynamic formData)
    {
        SessionId = sessionId;
        MD = formData.MD;
        PaRes = formData.PaRes;
        MdStatus = formData.MdStatus;
        Xid = formData.Xid;
        Cavv = formData.Cavv;
        Eci = formData.Eci;
        Hash = formData.Hash;
    }
}
