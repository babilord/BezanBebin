using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using System.Collections.Generic;

namespace BezanBebinApi.Core.Services;

public static class AppSettings
{
	public static string Otp_Send_Message;
	public static string OtpServiceCustomerId { get; set; }
	public static string OtpServiceApiKey { get; set; }
	public static string SmtpServer { get; set; }
	public static int SmtpPort { get; set; }
	public static string SmtpFrom { get; set; }
	public static string SmtpAppSecret { get; set; }
	public static string SmtpDisplayName { get; set; }
	public static string WebsiteBaseUrl { get; set; }
	public static EnvironmentTypeEnum Environment { get; set; }
	public static string? ContentRoot { get; set; }
	public static string ImageSize { get; set; }
	public static List<string> ImageFormat { get; set; }
	public static List<string> ImageBan { get; set; }
	public static string Decision { get; set; }
	public static string isMobile { get; set; }
	public static bool isDemo { get; set; }
	public static string? s3ApiHost { get; set; }
	public static string? s3Bucket { get; set; }
	public static string? s3AccessKey { get; set; }
	public static string? s3SecretKey { get; set; }

	public static JwtModel? JwtModel { get; set; }

    public static string sms_api { get; set; }
}



public class JwtModel
{
	public string Key { get; set; }
	public string Issuer { get; set; }
	public string Audience { get; set; }
	public int AccessTokenExpirationMinutes { get; set; }
	public int RefreshTokenExpirationMinutes { get; set; }
}


