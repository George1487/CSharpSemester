using System;
using Core.Services.Bills;
using Core.Services.Sessions;
using NSubstitute;
using Outbound.Models;
using Outbound.RepositoriesContracts;
using Xunit;

namespace CSharpSemester.Lab5.Tests;

public class Test
{
    [Fact]
    public void Withdrawal_ShouldUpdateBillBalance_WhenNormalBalance()
    {
        // Arrange
        IBillRepository billRepository = Substitute.For<IBillRepository>();
        IOperationsRepository operationsRepository = Substitute.For<IOperationsRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        ISystemPasswordManager passwordManager = Substitute.For<ISystemPasswordManager>();

        var sessionService = new SessionService(
            sessionRepository,
            billRepository,
            passwordManager);

        var billService = new BillService(
            operationsRepository,
            sessionService,
            billRepository);

        var sessionId = Guid.NewGuid();
        string billNumber = "123";
        string pin = "1111";

        sessionRepository.GetSession(sessionId).Returns(new SessionRecord(sessionId, SessionType.User, billNumber));
        billRepository.GetBill(billNumber).Returns(new BillRecord(billNumber, pin, 1000));

        // Act
        BillOperationResult result = billService.Withdrawal(sessionId, 300);

        // Assert
        Assert.IsType<BillOperationResult.Success>(result);
    }

    [Fact]
    public void Withdrawal_ShouldFail_WhenNegativeBalance()
    {
        // Arrange
        IBillRepository billRepository = Substitute.For<IBillRepository>();
        IOperationsRepository operationsRepository = Substitute.For<IOperationsRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        ISystemPasswordManager passwordManager = Substitute.For<ISystemPasswordManager>();

        var sessionService = new SessionService(
            sessionRepository,
            billRepository,
            passwordManager);

        var billService = new BillService(
            operationsRepository,
            sessionService,
            billRepository);

        var sessionId = Guid.NewGuid();
        string billNumber = "123";
        string pin = "1111";

        sessionRepository.GetSession(sessionId).Returns(new SessionRecord(sessionId, SessionType.User, billNumber));
        billRepository.GetBill(billNumber).Returns(new BillRecord(billNumber, pin, 150));

        // Act
        BillOperationResult result = billService.Withdrawal(sessionId, 300);

        // Assert
        Assert.IsType<BillOperationResult.Failure>(result);
    }

    [Fact]
    public void Replenishment_ShouldFail_Replenish()
    {
        // Arrange
        IBillRepository billRepository = Substitute.For<IBillRepository>();
        IOperationsRepository operationsRepository = Substitute.For<IOperationsRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        ISystemPasswordManager passwordManager = Substitute.For<ISystemPasswordManager>();

        var sessionService = new SessionService(
            sessionRepository,
            billRepository,
            passwordManager);

        var billService = new BillService(
            operationsRepository,
            sessionService,
            billRepository);

        var sessionId = Guid.NewGuid();
        string billNumber = "123";
        string pin = "1111";

        sessionRepository.GetSession(sessionId).Returns(new SessionRecord(sessionId, SessionType.User, billNumber));
        billRepository.GetBill(billNumber).Returns(new BillRecord(billNumber, pin, 150));

        // Act
        BillOperationResult result = billService.Replenishment(sessionId, 300);

        // Assert
        Assert.IsType<BillOperationResult.Success>(result);

        billRepository.Received(1).SaveBill(Arg.Is<BillRecord>(b =>
            b.BillNumber == billNumber && b.Balance == 450));

        operationsRepository.Received(1).SaveOperation(Arg.Any<OperationRecord>());
    }
}