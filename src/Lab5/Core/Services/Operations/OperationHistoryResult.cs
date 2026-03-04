using System.Collections.Generic;
using Core.Models.Operations;

namespace Core.Services.Operations;

public abstract record OperationHistoryResult
{
    private OperationHistoryResult() { }

    public sealed record Failure(string Reason) : OperationHistoryResult;

    public sealed record Success(IReadOnlyList<Operation> Operations) : OperationHistoryResult;
}