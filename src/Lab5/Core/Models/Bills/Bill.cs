namespace Core.Models.Bills;

public sealed record Bill(string BillNumber,
    string Pin,
    decimal Balance);