using System;

namespace Presentation.Http.Models;

public sealed record CreateBillRequest(Guid SessionId, string BillNumber, string Pin);