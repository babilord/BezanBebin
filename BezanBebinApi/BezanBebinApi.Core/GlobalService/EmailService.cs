using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.Core.Services;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;

namespace BezanBebinApi.Core.GlobalService;

public class EmailService : IEmailService
{

    private readonly EmailLogRepository _emailLogRepository;
    public EmailService(EmailLogRepository emailLogRepository)
    {
        _emailLogRepository = emailLogRepository;
    }
    public async Task<bool> SendEmail(string to, string toName, string subject, string body, string? userId)
    {
        try
        {

            var fromAddress = new MailAddress(AppSettings.SmtpFrom, AppSettings.SmtpDisplayName);
            var toAddress = new MailAddress(to, toName);
            var fromPassword = AppSettings.SmtpAppSecret;

            var smtp = new SmtpClient
            {
                Host = AppSettings.SmtpServer,
                Port = AppSettings.SmtpPort,
                EnableSsl = true,
                //DeliveryMethod = SmtpDeliveryMethod.Network,
                //UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            var message = new MailMessage(fromAddress, toAddress);
            message.IsBodyHtml = true;
            message.Subject = subject;
            message.Body = body;
            smtp.Send(message);

            await _emailLogRepository.Create(new EmailLog
            {
                FromEmail = $"{AppSettings.SmtpFrom}|{AppSettings.SmtpServer}|{AppSettings.SmtpPort}",
                MessageStatus = "Success",
                MessageType = MessageTypeEnum.OTP,
                ServiceType = ServiceEmailTypeEnum.local,
                Email = to,
                EmailName = toName,
                Subject = subject,
                Message = body,
                VerificationCode = "",
                UserId = userId
            });

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            await _emailLogRepository.Create(new EmailLog
            {
                FromEmail = $"{AppSettings.SmtpFrom}|{AppSettings.SmtpServer}|{AppSettings.SmtpPort}",
                MessageStatus = $"Faild : {ex.Message}",
                MessageType = MessageTypeEnum.OTP,
                ServiceType = ServiceEmailTypeEnum.local,
                Email = to,
                EmailName = toName,
                Subject = subject,
                Message = body,
                VerificationCode = "",
                UserId = userId
            });
            return false;
        }
    }

    public async Task<bool> SendEmail(string to, string toName, string subject, string code, string body, string? userId)
    {
        try
        {

            var fromAddress = new MailAddress(AppSettings.SmtpFrom, AppSettings.SmtpDisplayName);
            var toAddress = new MailAddress(to, toName);
            var fromPassword = AppSettings.SmtpAppSecret;

            var smtp = new SmtpClient
            {
                Host = AppSettings.SmtpServer,
                Port = AppSettings.SmtpPort,
                EnableSsl = true,
                //DeliveryMethod = SmtpDeliveryMethod.Network,
                //UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            var message = new MailMessage(fromAddress, toAddress);
            message.IsBodyHtml = true;
            message.Subject = subject;
            message.Body = body;
            smtp.Send(message);

            await _emailLogRepository.Create(new EmailLog
            {
                FromEmail = $"{AppSettings.SmtpFrom}|{AppSettings.SmtpServer}|{AppSettings.SmtpPort}",
                MessageStatus = "Success",
                MessageType = MessageTypeEnum.OTP,
                ServiceType = ServiceEmailTypeEnum.local,
                Email = to,
                EmailName = toName,
                Subject = subject,
                Message = body,
                VerificationCode = code,
                UserId = userId
            });

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            await _emailLogRepository.Create(new EmailLog
            {
                FromEmail = $"{AppSettings.SmtpFrom}|{AppSettings.SmtpServer}|{AppSettings.SmtpPort}",
                MessageStatus = $"Faild : {ex.Message}",
                MessageType = MessageTypeEnum.OTP,
                ServiceType = ServiceEmailTypeEnum.local,
                Email = to,
                EmailName = toName,
                Subject = subject,
                Message = body,
                VerificationCode = code,
                UserId = userId
            });
            return false;
        }
    }

    public async Task<EmailViewModel> SendOtpAsync(string email)
    {
        var optMessage = AppSettings.Otp_Send_Message;

        var random = new Random();
        var num = random.Next(10000, 99999);
        var verifyCode = num.ToString();
        bool emailStatus = false;

        if (AppSettings.isDemo || AppSettings.Environment == EnvironmentTypeEnum.Development)
        {
            verifyCode = "00000";
            await _emailLogRepository.Create(new EmailLog
            {
                FromEmail = $"{AppSettings.SmtpFrom}|{AppSettings.SmtpServer}|{AppSettings.SmtpPort}",
                MessageStatus = "Success",
                MessageType = MessageTypeEnum.OTP,
                ServiceType = ServiceEmailTypeEnum.local,
                Email = email,
                EmailName = "",
                Subject = "Otp",
                Message = optMessage + verifyCode,
                VerificationCode = verifyCode
            });
            emailStatus = true;
        }
        else
        {
            emailStatus = await SendEmail(email, "User", "Otp Send", verifyCode, optMessage + verifyCode, null);
        }

        if (!emailStatus)
        {
            return new EmailViewModel
            {
                MessageStatus = "Failed",
                MessageText = "Error Send Email",
                ServiceType = ServiceEmailTypeEnum.local,
                MessageType = MessageTypeEnum.OTP,
                Email = email,
            };
        }

        return new EmailViewModel()
        {
            MessageStatus = "Accepted",
            MessageText = "Message Is Send",
            ServiceType = ServiceEmailTypeEnum.local,
            MessageType = MessageTypeEnum.OTP,
            Email = email,
        };
    }



    public async Task<bool> VerifyOtpAsync(string email, string code)
    {
        var verificationCode = await _emailLogRepository
            .FindByConditionDesc(x => x.Email == email &&
            x.MessageType == MessageTypeEnum.OTP && x.ServiceType == ServiceEmailTypeEnum.local);

        return verificationCode.VerificationCode == code;
    }

    public async Task<string> GetVerificationCode(string email)
    {
        var verificationCode = await _emailLogRepository
            .FindByConditionDesc(x => x.Email == email &&
            x.MessageType == MessageTypeEnum.OTP && x.ServiceType == ServiceEmailTypeEnum.local);

        return verificationCode.VerificationCode;
    }

}