using System;
using Inbound.ServicesContracts;
using Microsoft.AspNetCore.Mvc;
using Presentation.Http.Models;
using System.Diagnostics;

namespace Presentation.Http.Controllers;

[ApiController]
[Route("/api/bill")]
public class BillsController : ControllerBase
{
    private readonly IBillUseCaseService _billUseCaseService;

    public BillsController(IBillUseCaseService billUseCaseService)
    {
        _billUseCaseService = billUseCaseService;
    }

    [HttpPost("create")]
    public ActionResult CreateBill([FromBody] CreateBillRequest request)
    {
        BillUseCaseResult result =
            _billUseCaseService.CreateBill(request.SessionId, request.BillNumber, request.Pin);

        return result switch
        {
            BillUseCaseResult.Success => Ok(),
            BillUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("balance")]
    public ActionResult<decimal> ShowBalance([FromQuery] Guid sessionId)
    {
        BillUseCaseResult result = _billUseCaseService.ShowBalance(sessionId);

        return result switch
        {
            BillUseCaseResult.Success success => Ok(success.Amount),
            BillUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("replenish")]
    public ActionResult Replenishment([FromBody] MoneyOperationRequest request)
    {
        BillUseCaseResult result =
            _billUseCaseService.Replenishment(request.SessionId, request.Amount);

        return result switch
        {
            BillUseCaseResult.Success success => Ok(success.Amount),
            BillUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public ActionResult Withdrawal([FromBody] MoneyOperationRequest request)
    {
        BillUseCaseResult result =
            _billUseCaseService.Withdrawal(request.SessionId, request.Amount);

        return result switch
        {
            BillUseCaseResult.Success success => Ok(success.Amount),
            BillUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("history")]
    public ActionResult ShowHistory([FromQuery] Guid sessionId)
    {
        OperationHistoryUseCaseResult result =
            _billUseCaseService.ShowHistory(sessionId);

        return result switch
        {
            OperationHistoryUseCaseResult.Success success => Ok(success.Operations),
            OperationHistoryUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    private ActionResult ChooseFailure(string reason)
    {
        if (reason.Contains("unauthorized", StringComparison.OrdinalIgnoreCase))
            return Unauthorized();

        return BadRequest(reason);
    }
}