using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

public class PatronService : IPatronService
{
    private readonly IPatronRepository _patronRepository;

    public PatronService(IPatronRepository patronRepository)
    {
        _patronRepository = patronRepository;
    }

    public async Task<MembershipRenewalStatus> RenovarAssociacao(int patronId)
    {
        var patron = await _patronRepository.ObterLeitor(patronId);
        if (patron == null)
            return MembershipRenewalStatus.LeitorNaoEncontrado;

        // don't allow to renew till 1 month before expiration
        if (patron.FimAssociacao >= DateTime.Now.AddMonths(1))
            return MembershipRenewalStatus.MuitoCedoParaRenovar;

        // don't allow to renew if patron has overdue loans
        if (patron.Emprestimos.Any(l => (l.DataDevolucao == null) && l.DataPrevistaDevolucao < DateTime.Now))
            return MembershipRenewalStatus.EmprestimoNaoDevolvido;

        patron.FimAssociacao = patron.FimAssociacao.AddYears(1);
        try{
            await _patronRepository.AtualizarLeitor(patron);
            return MembershipRenewalStatus.Sucesso;
        } catch (Exception e) {
            return MembershipRenewalStatus.Erro;
        }
    }
}



