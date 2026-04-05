using NSubstitute;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.LoanServiceTests;

public class ExtendLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly LoanService _loanService;

    public ExtendLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        _loanService = new LoanService(_mockLoanRepository);
    }

    [Fact(DisplayName = "LoanService.ProrrogarEmprestimo: Extends the loan successfully")]
    public async Task ExtendLoan_ExtendsLoanSuccessfully()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanDueDate = loan.DataPrevistaDevolucao;
        var loanId = loan.Id;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ProrrogarEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.Sucesso, extensionStatus);
        Assert.Equal(loanDueDate.AddDays(LoanService.DiasProrrogacao), loan.DataPrevistaDevolucao);
    }

    [Fact(DisplayName = "LoanService.ProrrogarEmprestimo: Returns EmprestimoNaoEncontrado if loan is not found")]
    public async Task ExtendLoan_ReturnsLoanNotFound()
    {
        // Arrange
        var loanId = 1;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns((Loan?)null);

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ProrrogarEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.EmprestimoNaoEncontrado, extensionStatus);
    }

    [Fact(DisplayName = "LoanService.ProrrogarEmprestimo: Returns AssociacaoExpirada if patron's membership is expired")]
    public async Task ExtendLoan_ReturnsMembershipExpired()
    {
        // Arrange
        var patron = PatronFactory.CreateExpiredPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        var loanDueDate = loan.DataPrevistaDevolucao;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ProrrogarEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.AssociacaoExpirada, extensionStatus);
        Assert.Equal(loanDueDate, loan.DataPrevistaDevolucao);
    }

    [Fact(DisplayName = "LoanService.ProrrogarEmprestimo: Returns EmprestimoDevolvido if loan is already returned")]
    public async Task ExtendLoan_ReturnsLoanReturned()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateReturnedLoanForPatron(patron);
        var loanId = loan.Id; 
        var loanDueDate = loan.DataPrevistaDevolucao;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ProrrogarEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.EmprestimoDevolvido, extensionStatus);
        Assert.Equal(loanDueDate, loan.DataPrevistaDevolucao);
    }

    [Fact(DisplayName = "LoanService.ProrrogarEmprestimo: Returns EmprestimoExpirado if loan is already expired")]
    public async Task ExtendLoan_ReturnsLoanExpired()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateExpiredLoanForPatron(patron);
        var loanId = loan.Id; 
        var loanDueDate = loan.DataPrevistaDevolucao;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ProrrogarEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.EmprestimoExpirado, extensionStatus);
        Assert.Equal(loanDueDate, loan.DataPrevistaDevolucao);
    }
}



