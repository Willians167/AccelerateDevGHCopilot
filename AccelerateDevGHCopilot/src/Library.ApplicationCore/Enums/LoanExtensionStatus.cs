using System.ComponentModel;

namespace Library.ApplicationCore.Enums;

public enum LoanExtensionStatus
{
    [Description("A prorrogação do empréstimo foi realizada com sucesso.")]
    Sucesso,

    [Description("Empréstimo não encontrado.")]
    EmprestimoNaoEncontrado,

    [Description("Não é possível prorrogar o empréstimo, pois ele já expirou. Devolva o livro.")]
    EmprestimoExpirado,

    [Description("Não é possível prorrogar o empréstimo porque a associação do leitor está expirada.")]
    AssociacaoExpirada,

    [Description("Não é possível prorrogar o empréstimo porque o livro já foi devolvido.")]
    EmprestimoDevolvido,

    [Description("Não foi possível prorrogar o empréstimo devido a um erro.")]
    Erro
}


