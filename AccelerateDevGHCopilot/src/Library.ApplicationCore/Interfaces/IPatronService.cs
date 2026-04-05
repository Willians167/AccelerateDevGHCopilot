using Library.ApplicationCore.Enums;

public interface IPatronService
{
    Task<MembershipRenewalStatus> RenovarAssociacao(int patronId);
}



