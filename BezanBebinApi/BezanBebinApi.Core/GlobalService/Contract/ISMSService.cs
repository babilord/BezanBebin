
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using System.Threading.Tasks;

namespace BezanBebinApi.Core.GlobalService.Contract;

public interface ISMSService
{
    /*Task<MessageResource> SendSms(string PhoneNumber, string Message, ServiceSmsType ServiceType, MessageTypeEnum SmsType,string? UserId);
    Task<MessageResource> SendSms(string PhoneNumber, string Message, string Code, ServiceSmsType ServiceType, MessageTypeEnum SmsType, string? UserId);*/
    Task<SmsViewModel> SendOtpAsync(string phoneNumber);
    Task<bool> VerifyOtpAsync(string phoneNumber, string codeo);
    Task<string> GetVerificationCode(string phoneNumber);
}