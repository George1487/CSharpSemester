using System;
using Inbound.ServicesContracts;
using Microsoft.AspNetCore.Mvc;
using Presentation.Http.Models;
using System.Diagnostics;

namespace Presentation.Http.Controllers;

[ApiController]
[Route("/api/session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionUseCaseService _sessionUseCaseService;

    public SessionController(ISessionUseCaseService sessionUseCaseService)
    {
        _sessionUseCaseService = sessionUseCaseService;
    }

    [HttpPost("user")]
    public ActionResult<Guid> CreateUserSession([FromBody] CreateUserSessionRequest request)
    {
        SessionUseCaseResult result =
            _sessionUseCaseService.CreateUserSession(request.BillNumber, request.Pin);

        return result switch
        {
            SessionUseCaseResult.Success success => Ok(success.SessionId),
            SessionUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<Guid> CreateAdminSession([FromBody] CreateAdminSessionRequest request)
    {
        SessionUseCaseResult result =
            _sessionUseCaseService.CreateAdminSession(request.SystemPassword);

        return result switch
        {
            SessionUseCaseResult.Success success => Ok(success.SessionId),
            SessionUseCaseResult.Failure failure => ChooseFailure(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    private ActionResult ChooseFailure(string reason)
    {
        if (reason.Contains("Wrong", StringComparison.OrdinalIgnoreCase))
            return Unauthorized();

        return BadRequest(reason);
    }
}