using System.ComponentModel;

namespace Library.ApplicationCore.Enums;

public enum MembershipRenewalStatus
{
    [Description("A renovaÃ§Ã£o da associaÃ§Ã£o foi realizada com sucesso.")]
    Sucesso,

    [Description("Leitor nÃ£o encontrado.")]
    LeitorNaoEncontrado,

    [Description("Ainda Ã© cedo para renovar a associaÃ§Ã£o.")]
    MuitoCedoParaRenovar,

    [Description("NÃ£o Ã© possÃ­vel renovar a associaÃ§Ã£o devido a emprÃ©stimo pendente.")]
    EmprestimoNaoDevolvido,

    [Description("NÃ£o foi possÃ­vel renovar a associaÃ§Ã£o devido a um erro.")]
    Erro
}



