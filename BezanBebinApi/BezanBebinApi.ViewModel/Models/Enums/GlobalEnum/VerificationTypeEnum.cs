namespace BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

public enum VerificationTypeEnum
{

    NotVerified = 0,
    SecondVerification,
    MaxAttemptsReached,
    WaitForApproval,
    VerifiedByApi,
    VerifiedByAdmin,
    AlreadyVerified,
    Rejected,
}