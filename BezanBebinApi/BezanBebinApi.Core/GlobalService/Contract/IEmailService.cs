using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using System.Threading.Tasks;

namespace BezanBebinApi.Core.GlobalService.Contract;

public interface IEmailService
{
    Task<bool> SendEmail(string to, string toName, string subject, string body, string? userId);
    Task<bool> SendEmail(string to, string toName, string subject, string code, string body, string? userId);
    Task<EmailViewModel> SendOtpAsync(string email);
    Task<bool> VerifyOtpAsync(string email, string code);
    Task<string> GetVerificationCode(string email);
}

