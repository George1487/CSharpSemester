using System.Collections.Generic;
using Outbound.Models;

namespace Outbound.RepositoriesContracts;

public interface IOperationsRepository
{
    IReadOnlyList<OperationRecord> GetOperations(string billNumber);

    void SaveOperation(OperationRecord operation);
}