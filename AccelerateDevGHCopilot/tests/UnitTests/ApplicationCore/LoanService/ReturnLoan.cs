using NSubstitute;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.LoanServiceTests;

public class ReturnLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly LoanService _loanService;

    public ReturnLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        _loanService = new LoanService(_mockLoanRepository);
    }

    [Fact(DisplayName = "LoanService.DevolverEmprestimo: Returns EmprestimoNaoEncontrado if loan is not found")]
    public async Task ReturnLoan_ReturnsLoanNotFound()
    {
        // Arrange
        var loanId = 1;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns((Loan?)null);

        // Act
        LoanReturnStatus returnStatus = await _loanService.DevolverEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.EmprestimoNaoEncontrado, returnStatus);
    }

    [Fact(DisplayName = "LoanService.DevolverEmprestimo: Returns JaDevolvido if loan is already returned")]
    public async Task ReturnLoan_ReturnsAlreadyReturned()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateReturnedLoanForPatron(patron);
        var loanId = loan.Id;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanReturnStatus returnStatus = await _loanService.DevolverEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.JaDevolvido, returnStatus);
    }

    [Fact(DisplayName = "LoanService.DevolverEmprestimo: Returns Sucesso and updates return date for a patron with current membership")]
    public async Task ReturnLoan_ReturnsSuccessAndUpdateReturnDate()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanReturnStatus returnStatus = await _loanService.DevolverEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.Sucesso, returnStatus);
        Assert.NotNull(loan.DataDevolucao);
    }

    [Fact(DisplayName = "LoanService.DevolverEmprestimo: Returns Sucesso and updates return date for an expired loan")]
    public async Task ReturnLoan_ReturnsSuccessAndUpdateReturnDateForExpiredLoan()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateExpiredLoanForPatron(patron);
        var loanId = loan.Id;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanReturnStatus returnStatus = await _loanService.DevolverEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.Sucesso, returnStatus);
        Assert.NotNull(loan.DataDevolucao);
    }

    [Fact(DisplayName = "LoanService.DevolverEmprestimo: Returns Sucesso and updates return date for a patron with expired membership")]
    public async Task ReturnLoan_ReturnsSuccessAndUpdateReturnDateForExpiredPatron()
    {
        // Arrange
        var patron = PatronFactory.CreateExpiredPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        _mockLoanRepository.ObterEmprestimo(loanId).Returns(loan);

        // Act
        LoanReturnStatus returnStatus = await _loanService.DevolverEmprestimo(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.Sucesso, returnStatus);
        Assert.NotNull(loan.DataDevolucao);
    }
}



