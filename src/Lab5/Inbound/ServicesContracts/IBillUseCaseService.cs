using System;

namespace Inbound.ServicesContracts;

public interface IBillUseCaseService
{
    BillUseCaseResult CreateBill(Guid sessionId, string billNumber, string pin);

    BillUseCaseResult ShowBalance(Guid sessionId);

    BillUseCaseResult Replenishment(Guid sessionId, decimal amount);

    BillUseCaseResult Withdrawal(Guid sessionId, decimal amount);

    OperationHistoryUseCaseResult ShowHistory(Guid sessionId);
}