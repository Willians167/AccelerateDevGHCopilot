using System.ComponentModel;

namespace Library.ApplicationCore.Enums;

public enum LoanReturnStatus
{
    [Description("Livro devolvido com sucesso.")]
    Sucesso,

    [Description("Empréstimo não encontrado.")]
    EmprestimoNaoEncontrado,

    [Description("Não é possível devolver o livro, pois ele já foi devolvido.")]
    JaDevolvido,

    [Description("Não foi possível devolver o livro devido a um erro.")]
    Erro
}


