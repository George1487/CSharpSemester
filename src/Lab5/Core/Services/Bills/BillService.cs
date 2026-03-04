using System;
using System.Collections.Generic;
using Core.Models.Bills;
using Core.Models.Operations;
using Core.Services.Operations;
using Core.Services.Sessions;
using Outbound.Models;
using Outbound.RepositoriesContracts;

namespace Core.Services.Bills;

public class BillService
{
    private readonly IOperationsRepository _operationsRepository;

    private readonly IBillRepository _billRepository;

    private readonly SessionService _sessionService;

    public BillService(
        IOperationsRepository operationsRepository,
        SessionService sessionService,
        IBillRepository billRepository)
    {
        _operationsRepository = operationsRepository;
        _sessionService = sessionService;
        _billRepository = billRepository;
    }

    public BillOperationResult CreateBill(Guid sessionId, string billNumber, string pin)
    {
        SessionCheckResult rightsStatus = _sessionService.CheckAdminSession(sessionId);
        if (rightsStatus is SessionCheckResult.Failure failure)
            return new BillOperationResult.Failure(failure.Reason);

        var bill = new Bill(billNumber, pin, 0);
        BillRecord? billRecord = ToRecord(bill);
        if (_billRepository.GetBill(billRecord.BillNumber) == null)
        {
            _billRepository.SaveBill(billRecord);
            return new BillOperationResult.Success(0);
        }

        return new BillOperationResult.Failure("Bill already exists");
    }

    public BillOperationResult ShowBill(Guid sessionId)
    {
        SessionCheckResult rightsStatus = _sessionService.CheckUserSession(sessionId);
        if (rightsStatus is SessionCheckResult.Failure failure)
            return new BillOperationResult.Failure(failure.Reason);

        var success = (SessionCheckResult.Success)rightsStatus;

        string billId = success.BillId;
        BillRecord? billRecord = _billRepository.GetBill(billId);
        if (billRecord == null)
            return new BillOperationResult.Failure("Bill not found");

        Bill bill = FromRecord(billRecord);
        return new BillOperationResult.Success(bill.Balance);
    }

    public BillOperationResult Replenishment(Guid sessionId, decimal amount)
    {
        if (amount <= 0)
            return new BillOperationResult.Failure("Bill amount cannot be negative");

        SessionCheckResult rightsStatus = _sessionService.CheckUserSession(sessionId);
        if (rightsStatus is SessionCheckResult.Failure failure)
            return new BillOperationResult.Failure(failure.Reason);

        var success = (SessionCheckResult.Success)rightsStatus;

        string billId = success.BillId;
        BillRecord? billRecord = _billRepository.GetBill(billId);
        if (billRecord == null)
            return new BillOperationResult.Failure("Bill not found");

        Bill bill = FromRecord(billRecord);
        decimal result = bill.Balance + amount;
        var operation = new OperationRecord(
            sessionId,
            OperationType.Replenishment,
            billId,
            amount,
            result);
        _operationsRepository.SaveOperation(operation);
        bill = new Bill(bill.BillNumber, bill.Pin, result);
        _billRepository.SaveBill(ToRecord(bill));

        return new BillOperationResult.Success(0);
    }

    public BillOperationResult Withdrawal(Guid sessionId, decimal amount)
    {
        if (amount <= 0)
            return new BillOperationResult.Failure("Bill amount cannot be negative");

        SessionCheckResult rightsStatus = _sessionService.CheckUserSession(sessionId);
        if (rightsStatus is SessionCheckResult.Failure failure)
            return new BillOperationResult.Failure(failure.Reason);

        var success = (SessionCheckResult.Success)rightsStatus;

        string billId = success.BillId;
        BillRecord? billRecord = _billRepository.GetBill(billId);
        if (billRecord == null)
            return new BillOperationResult.Failure("Bill not found");

        Bill bill = FromRecord(billRecord);
        decimal result = bill.Balance - amount;
        if (result < 0)
            return new BillOperationResult.Failure("Not enough money");

        var operation = new OperationRecord(
            sessionId,
            OperationType.Withdrawal,
            billId,
            amount,
            result);
        _operationsRepository.SaveOperation(operation);
        bill = new Bill(bill.BillNumber, bill.Pin, result);
        _billRepository.SaveBill(ToRecord(bill));

        return new BillOperationResult.Success(0);
    }

    public OperationHistoryResult ShowHistory(Guid sessionId)
    {
        SessionCheckResult rightsStatus = _sessionService.CheckUserSession(sessionId);
        if (rightsStatus is SessionCheckResult.Failure failure)
            return new OperationHistoryResult.Failure(failure.Reason);

        var success = (SessionCheckResult.Success)rightsStatus;

        string billId = success.BillId;
        BillRecord? billRecord = _billRepository.GetBill(billId);
        if (billRecord == null)
            return new OperationHistoryResult.Failure("Bill not found");

        IReadOnlyList<OperationRecord> historyRecord = _operationsRepository.GetOperations(billRecord.BillNumber);
        if (historyRecord.Count == 0)
            return new OperationHistoryResult.Failure("No history found");

        IReadOnlyList<Operation> history = FromOperationRecord(historyRecord);
        return new OperationHistoryResult.Success(history);
    }

    private BillRecord ToRecord(Bill bill)
    {
        return new BillRecord(bill.BillNumber, bill.Pin, bill.Balance);
    }

    private Bill FromRecord(BillRecord record)
    {
        return new Bill(record.BillNumber, record.Pin, record.Balance);
    }

    private List<Operation> FromOperationRecord(IReadOnlyList<OperationRecord> operationsRecords)
    {
        var operations = new List<Operation>();
        foreach (OperationRecord operationRecord in operationsRecords)
        {
            if (operationRecord.Type == OperationType.Replenishment)
            {
                var operation = new Operation.Replenishment(
                    operationRecord.Id,
                    operationRecord.BillNumber,
                    operationRecord.Amount,
                    operationRecord.BalanceAfter);
                operations.Add(operation);
            }
            else
            {
                var operation = new Operation.Withdrawal(
                    operationRecord.Id,
                    operationRecord.BillNumber,
                    operationRecord.Amount,
                    operationRecord.BalanceAfter);
                operations.Add(operation);
            }
        }

        return operations;
    }
}