using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.Core.Services;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.Validation;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using System;
using System.Threading.Tasks;

namespace BezanBebinApi.Core.GlobalService;
public class SMSService : ISMSService
{
    private readonly SmsLogRepository _smsLogRepository;
    public SMSService(SmsLogRepository smsLogRepository)
    {
        _smsLogRepository = smsLogRepository;
    }

    /*    public async Task<MessageResource> SendSms(string PhoneNumber, string Message, ServiceSmsType ServiceType, MessageTypeEnum SmsType, string? UserId)
        {
            var accountSid = AppSettings.TWILIO_ACCOUNT_SID;
            var authToken = AppSettings.TWILIO_AUTH_TOKEN;
            TwilioClient.Init(accountSid, authToken);

            var fromNumber = AppSettings.Twilio_From_Number;
            var message = await MessageResource.CreateAsync(
                                body: Message,
                                to: PhoneNumber,
                                from: fromNumber);
            await _smsLogRepository.Create(new SmsLog
            {
                Message = Message,
                MessageStatus = message.Status.ToString(),
                MessageType = SmsType,
                PhoneNumber = PhoneNumber,
                VerificationCode = "",
                UserId = UserId,
                ServiceSmsType = ServiceType,
                Sid = message.Sid,

            });
            return message;
        }

        public async Task<MessageResource> SendSms(string PhoneNumber, string Message, string Code, ServiceSmsType ServiceType, MessageTypeEnum SmsType, string? UserId)
        {
            var accountSid = AppSettings.TWILIO_ACCOUNT_SID;
            var authToken = AppSettings.TWILIO_AUTH_TOKEN;
            TwilioClient.Init(accountSid, authToken);

            var fromNumber = AppSettings.Twilio_From_Number;
            var message = await MessageResource.CreateAsync(
                                body: Message,
                                to: PhoneNumber,
                                from: fromNumber);

            await _smsLogRepository.Create(new SmsLog
            {
                Message = Message,
                MessageStatus = message.Status.ToString(),
                MessageType = MessageTypeEnum.OTP,
                PhoneNumber = PhoneNumber,
                VerificationCode = Code,
                UserId = UserId,
                ServiceSmsType = ServiceType,
                Sid = message.Sid,
            });
            return message;
        }*/

    public async Task<SmsViewModel> SendOtpAsync(string phoneNumber)
    {
        //throw new NotImplementedException();
        var checkOtpStatus = _smsLogRepository.GetALlFilteredByCount(x => x.PhoneNumber == phoneNumber && x.MessageType == MessageTypeEnum.OTP);
        if (checkOtpStatus >= 2)
        {
            var LastSmsLog = await _smsLogRepository.FindByConditionDesc(x => x.PhoneNumber == phoneNumber && x.MessageType == MessageTypeEnum.OTP);
            TimeSpan timeSpan = DateTime.Now.ToLocalTime() - LastSmsLog.CreatedOn.ToLocalTime();
            if (timeSpan.TotalMinutes < 5)
            {
                return new SmsViewModel
                {
                    MessageStatus = MessageStatusEnum.Error,
                    MessageText = "Sending more messages than allowed. Please try again in 5 minutes Or Chenged Verify type",
                    ServiceType = ServiceSmsType.TWILIO,
                    SmsType = MessageTypeEnum.OTP,
                    PhoneNumber = phoneNumber,
                };
            }
        }

        var optMessage = AppSettings.Otp_Send_Message;

        var random = new Random();
        var num = random.Next(10000, 99999);
        var verifyCode = num.ToString();



        MessageStatusEnum messageResource = MessageStatusEnum.Error;

        /*if (AppSettings.isDemo || AppSettings.Environment == EnvironmentTypeEnum.Development)
        {
            verifyCode = "00000";
            await _smsLogRepository.Create(
                new SmsLog
                {
                    Message = optMessage + verifyCode,
                    MessageStatus = "Success",
                    MessageType = MessageTypeEnum.OTP,
                    PhoneNumber = phoneNumber.PhoneNumberNormal(),
                    VerificationCode = verifyCode,
                    ServiceSmsType = ServiceSmsType.KavehNegar,
                    Sid = "demo"
                });

            return new SmsViewModel()
            {
                MessageStatus  = MessageStatusEnum.Success,
                MessageText = "Message Is Send",
                ServiceType = ServiceSmsType.TWILIO,
                SmsType = MessageTypeEnum.OTP,
                PhoneNumber = phoneNumber,
            };
        }
        else
        {*/
        try
        {
            Kavenegar.KavenegarApi api = new Kavenegar.KavenegarApi(AppSettings.sms_api);
            var result = api.VerifyLookup(phoneNumber, verifyCode, "verify-bzanbbin"); //  Send("SenderLine", "Your Receptor", "خدمات پیام کوتاه کاوه نگار");
            messageResource = MessageStatusEnum.Success;

            await _smsLogRepository.Create(
                new SmsLog
                {
                    Message = optMessage + verifyCode,
                    MessageStatus = "Success",
                    MessageType = MessageTypeEnum.OTP,
                    PhoneNumber = phoneNumber.PhoneNumberNormal(),
                    VerificationCode = verifyCode,
                    ServiceSmsType = ServiceSmsType.KavehNegar,
                    Sid = result.Messageid.ToString()
                });
            /*foreach (var r in result.)
            {
                Console.Write("r.Messageid.ToString()");
            }*/
        }
        catch (Kavenegar.Exceptions.ApiException ex)
        {
            Console.Write("Message : " + ex.Message);
        }
        catch (Kavenegar.Exceptions.HttpException ex)
        {
            Console.Write("Message : " + ex.Message);
        }
        //}

        if (messageResource == null)
        {
            return new SmsViewModel
            {
                MessageStatus = messageResource,
                MessageText = "Error",
                ServiceType = ServiceSmsType.TWILIO,
                SmsType = MessageTypeEnum.OTP,
                PhoneNumber = phoneNumber,
            };
        }

        return new SmsViewModel()
        {
            MessageStatus = messageResource,
            MessageText = messageResource == MessageStatusEnum.Success ? "Message Is Send" : "Error Message Send",
            ServiceType = ServiceSmsType.KavehNegar,
            SmsType = MessageTypeEnum.OTP,
            PhoneNumber = phoneNumber,
        };
    }



    public async Task<bool> VerifyOtpAsync(string phoneNumber, string code)
    {
        var verificationCode = await _smsLogRepository
            .FindByConditionDesc(x => x.PhoneNumber == phoneNumber.PhoneNumberNormal() &&
            x.MessageType == MessageTypeEnum.OTP && x.ServiceSmsType == ServiceSmsType.TWILIO);

        return verificationCode.VerificationCode == code;
    }

    public async Task<string> GetVerificationCode(string phoneNumber)
    {
        var verificationCode = await _smsLogRepository
            .FindByConditionDesc(x => x.PhoneNumber == phoneNumber.PhoneNumberNormal() &&
            x.MessageType == MessageTypeEnum.OTP && x.ServiceSmsType == ServiceSmsType.KavehNegar);

        return verificationCode.VerificationCode;
    }

}