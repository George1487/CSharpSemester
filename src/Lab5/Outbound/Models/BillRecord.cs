namespace Outbound.Models;

public sealed record BillRecord(
    string BillNumber,
    string Pin,
    decimal Balance);
