using System;
using Outbound.Models;
using Outbound.RepositoriesContracts;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Infrastructure.InMemory;

public class InMemoryOperationsRepository : IOperationsRepository
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<OperationRecord>> _operations = new();

    public IReadOnlyList<OperationRecord> GetOperations(string billNumber)
    {
        if (_operations.TryGetValue(billNumber, out ConcurrentQueue<OperationRecord>? queue) is false)
            return Array.Empty<OperationRecord>();

        return queue.ToArray();
    }

    public void SaveOperation(OperationRecord operation)
    {
        ConcurrentQueue<OperationRecord> queue =
            _operations.GetOrAdd(operation.BillNumber, _ => new ConcurrentQueue<OperationRecord>());

        queue.Enqueue(operation);
    }
}