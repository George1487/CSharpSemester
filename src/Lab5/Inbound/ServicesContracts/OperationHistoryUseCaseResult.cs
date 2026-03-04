using System.Collections.Generic;
using Inbound.Models;

namespace Inbound.ServicesContracts;

public abstract record OperationHistoryUseCaseResult
{
    private OperationHistoryUseCaseResult() { }

    public sealed record Failure(string Reason) : OperationHistoryUseCaseResult;

    public sealed record Success(IReadOnlyList<InputOperationRecord> Operations) : OperationHistoryUseCaseResult;
}