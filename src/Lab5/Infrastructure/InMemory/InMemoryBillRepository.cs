using Outbound.Models;
using Outbound.RepositoriesContracts;
using System.Collections.Concurrent;

namespace Infrastructure.InMemory;

public class InMemoryBillRepository : IBillRepository
{
    private readonly ConcurrentDictionary<string, BillRecord> _bills = new();

    public BillRecord? GetBill(string billId)
    {
        _bills.TryGetValue(billId, out BillRecord? bill);
        return bill;
    }

    public void SaveBill(BillRecord bill)
    {
        _bills[bill.BillNumber] = bill;
    }
}