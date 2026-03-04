using System;

namespace Presentation.Http.Models;

public sealed record MoneyOperationRequest(Guid SessionId, decimal Amount);