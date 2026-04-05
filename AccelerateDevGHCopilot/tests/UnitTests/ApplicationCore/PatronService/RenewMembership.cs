using NSubstitute;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.PatronServiceTests;

public class RenewMembershipTest
{
    private readonly IPatronRepository _mockPatronRepository;
    private readonly PatronService _patronService;

    public RenewMembershipTest()
    {
        _mockPatronRepository = Substitute.For<IPatronRepository>();
        _patronService = new PatronService(_mockPatronRepository);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Renews the membership successfully without loans")]
    public async Task RenewMembership_RenewsMembershipSuccessfully()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var membershipEnd = patron.FimAssociacao;
        var patronId = patron.Id;
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Sucesso, renewalStatus);
        Assert.Equal(membershipEnd.AddYears(1), patron.FimAssociacao);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Renews the membership successfully with expired membership")]
    public async Task RenewMembership_RenewsMembershipSuccessfullyWithExpiredMembership()
    {
        // Arrange
        //var membershipEnd = DateTime.Now.AddMonths(-2);
        var patron = PatronFactory.CreateExpiredPatron();
        var membershipEnd = patron.FimAssociacao;
        var patronId = patron.Id;
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Sucesso, renewalStatus);
        Assert.Equal(membershipEnd.AddYears(1), patron.FimAssociacao);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Renews the membership successfully with returned loans")]
    public async Task RenewMembership_RenewsMembershipSuccessfullyWithReturnedLoans()
    {
        // Arrange
        var membershipEnd = DateTime.Now.AddDays(1);
        var patron = PatronFactory.CreateCurrentPatron();
        patron.FimAssociacao = membershipEnd;
        var patronId = patron.Id;
        patron.Emprestimos = new List<Loan> {
            LoanFactory.CreateReturnedLoanForPatron(patron)
        };
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Sucesso, renewalStatus);
        Assert.Equal(membershipEnd.AddYears(1), patron.FimAssociacao);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Renews the membership successfully with current loans")]
    public async Task RenewMembership_RenewsMembershipSuccessfullyWithCurrentLoans()
    {
        // Arrange
        var membershipEnd = DateTime.Now.AddDays(1);
        var patron = PatronFactory.CreateCurrentPatron();
        patron.FimAssociacao = membershipEnd;
        var patronId = patron.Id;
        patron.Emprestimos = new List<Loan> {
            LoanFactory.CreateCurrentLoanForPatron(patron)
        };
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Sucesso, renewalStatus);
        Assert.Equal(membershipEnd.AddYears(1), patron.FimAssociacao);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Returns LeitorNaoEncontrado if patron is not found")]
    public async Task RenewMembership_ReturnsPatronNotFound()
    {
        // Arrange
        var patronId = 42;
        _mockPatronRepository.ObterLeitor(patronId).Returns((Leitor?)null);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.LeitorNaoEncontrado, renewalStatus);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Returns MuitoCedoParaRenovar if renewal is not allowed yet")]
    public async Task RenewMembership_ReturnsTooEarlyToRenew()
    {
        // Arrange
        var patron = PatronFactory.CreateTooEarlyToRenewPatron();
        var patronId = patron.Id;
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.MuitoCedoParaRenovar, renewalStatus);
    }

    [Fact(DisplayName = "PatronService.RenovarAssociacao: Returns EmprestimoNaoDevolvido if patron has overdue loans")]
    public async Task RenewMembership_ReturnsLoanNotReturned()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var patronId = patron.Id;
        patron.Emprestimos = new List<Loan> {
            LoanFactory.CreateExpiredLoanForPatron(patron)
        };
        _mockPatronRepository.ObterLeitor(patronId).Returns(patron);

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenovarAssociacao(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.EmprestimoNaoDevolvido, renewalStatus);
    }
}



