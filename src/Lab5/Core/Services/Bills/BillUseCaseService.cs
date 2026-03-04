using System;
using System.Collections.Generic;
using Core.Models.Operations;
using Core.Services.Operations;
using Inbound.Models;
using Inbound.ServicesContracts;

namespace Core.Services.Bills;

public class BillUseCaseService : IBillUseCaseService
{
    private readonly BillService _billService;

    public BillUseCaseService(BillService billService)
    {
        _billService = billService;
    }

    public BillUseCaseResult CreateBill(Guid sessionId, string billNumber, string pin)
    {
        BillOperationResult coreResult = _billService.CreateBill(sessionId, billNumber, pin);
        return FromCoreBill(coreResult);
    }

    public BillUseCaseResult ShowBalance(Guid sessionId)
    {
        BillOperationResult coreResult = _billService.ShowBill(sessionId);
        return FromCoreBill(coreResult);
    }

    public BillUseCaseResult Replenishment(Guid sessionId, decimal amount)
    {
        BillOperationResult coreResult = _billService.Replenishment(sessionId, amount);
        return FromCoreBill(coreResult);
    }

    public BillUseCaseResult Withdrawal(Guid sessionId, decimal amount)
    {
        BillOperationResult coreResult = _billService.Withdrawal(sessionId, amount);
        return FromCoreBill(coreResult);
    }

    public OperationHistoryUseCaseResult ShowHistory(Guid sessionId)
    {
        OperationHistoryResult coreResult = _billService.ShowHistory(sessionId);
        return FromCoreOperationResult(coreResult);
    }

    private BillUseCaseResult FromCoreBill(BillOperationResult result)
    {
        if (result is BillOperationResult.Failure failure)
            return new BillUseCaseResult.Failure(failure.Reason);

        var success = (BillOperationResult.Success)result;
        return new BillUseCaseResult.Success(success.Amount);
    }

    private OperationHistoryUseCaseResult FromCoreOperationResult(OperationHistoryResult result)
    {
        if (result is OperationHistoryResult.Failure failure)
            return new OperationHistoryUseCaseResult.Failure(failure.Reason);

        var success = (OperationHistoryResult.Success)result;
        IReadOnlyList<InputOperationRecord> operationsList = FromCoreOperations(success.Operations);
        return new OperationHistoryUseCaseResult.Success(operationsList);
    }

    private List<InputOperationRecord> FromCoreOperations(IReadOnlyList<Operation> result)
    {
        var operationRecords = new List<InputOperationRecord>();
        foreach (Operation operation in result)
        {
            if (operation is Operation.Replenishment replenishment)
            {
                var record = new InputOperationRecord.Replenishment(
                    replenishment.BillNumber,
                    replenishment.Amount,
                    replenishment.BalanceAfter);
                operationRecords.Add(record);
            }
            else
            {
                var withdrawal = (Operation.Withdrawal)operation;
                var record = new InputOperationRecord.Withdrawal(
                    withdrawal.BillNumber,
                    withdrawal.Amount,
                    withdrawal.BalanceAfter);
                operationRecords.Add(record);
            }
        }

        return operationRecords;
    }
}