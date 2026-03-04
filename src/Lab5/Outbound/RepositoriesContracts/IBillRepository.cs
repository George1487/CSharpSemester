using Outbound.Models;

namespace Outbound.RepositoriesContracts;

public interface IBillRepository
{
    BillRecord? GetBill(string billId);

    void SaveBill(BillRecord bill);
}