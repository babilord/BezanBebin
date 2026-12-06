using BezanBebinApi.DAL;
using rentazon.DAL.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using BezanBebinApi.Core.Services;
using Microsoft.Extensions.Options;

namespace BezanBebinApi.IocLayer;

public static class SingletonService
{

    public static void AddSingletonService(this IServiceCollection services, IConfiguration Configuration)
    {
        #region DbContext SqlServer
        string cnnSql = Configuration.GetConnectionString("SqlConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (Environment.GetEnvironmentVariable("SqlConnection") == null)
            {
                options.UseSqlServer(Configuration.GetConnectionString("SqlConnection"));
            }
            else
            {
                options.UseSqlServer(Environment.GetEnvironmentVariable("SqlConnection"));
            }
        }
        );
        #endregion

        /*#region DbContext PostgreSql
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (Environment.GetEnvironmentVariable("SqlConnection") == null)
            {
                options.UseNpgsql(Configuration.GetConnectionString("SqlConnection"));
            }
            else
            {
                options.UseNpgsql(Environment.GetEnvironmentVariable("SqlConnection"));
            }
        });
        #endregion*/

        /*#region IOC
        services.AddSingleton(typeof(ChannelQueue<>));

        #region Mongo Singleton Injection
        string cnnMongo = Configuration.GetConnectionString("MongoConnection");
        var mongoClient = new MongoClient(connectionString: cnnMongo);
        var mongoDatabase = mongoClient.GetDatabase("RentazonApi");
        services.AddSingleton(mongoDatabase);
        #endregion

        #endregion*/
    }

    public static void AppSettingConfig(this IServiceCollection services, IConfiguration configuration)
    {
        if (Environment.GetEnvironmentVariable("demo") == null) AppSettings.isDemo = false;
        else AppSettings.isDemo = true;

        if (Environment.GetEnvironmentVariable("SmtpServer") == null) AppSettings.SmtpServer = configuration["AppSettings:SmtpServer"]!;
        else AppSettings.SmtpServer = Environment.GetEnvironmentVariable("SmtpServer")!;

        if (Environment.GetEnvironmentVariable("SmtpPort") == null) AppSettings.SmtpPort = int.Parse(configuration["AppSettings:SmtpPort"]!);
        else AppSettings.SmtpPort = int.Parse(Environment.GetEnvironmentVariable("SmtpPort")!);

        if (AppSettings.isDemo)
        {
            AppSettings.SmtpFrom = "kivonk2@gmail.com";
            AppSettings.SmtpAppSecret = "bxgn slxw nauz hqry";
        }
        else
        {
            if (Environment.GetEnvironmentVariable("SmtpFrom") == null) AppSettings.SmtpFrom = configuration["AppSettings:SmtpFrom"]!;
            else AppSettings.SmtpFrom = Environment.GetEnvironmentVariable("SmtpFrom")!;

            if (Environment.GetEnvironmentVariable("SmtpAppSecret") == null) AppSettings.SmtpAppSecret = configuration["AppSettings:SmtpAppSecret"]!;
            else AppSettings.SmtpAppSecret = Environment.GetEnvironmentVariable("SmtpAppSecret")!;
        }

        if (Environment.GetEnvironmentVariable("SmtpDisplayName") == null) AppSettings.SmtpDisplayName = configuration["AppSettings:SmtpDisplayName"]!;
        else AppSettings.SmtpDisplayName = Environment.GetEnvironmentVariable("SmtpDisplayName")!;

        if (Environment.GetEnvironmentVariable("WebsiteBaseUrl") == null) AppSettings.WebsiteBaseUrl = configuration["AppSettings:WebsiteBaseUrl"]!;
        else AppSettings.WebsiteBaseUrl = Environment.GetEnvironmentVariable("WebsiteBaseUrl")!;

        if (Environment.GetEnvironmentVariable("Otp_Send_Message") == null) AppSettings.Otp_Send_Message = configuration["AppSettings:Otp_Send_Message"]!;
        else AppSettings.Otp_Send_Message = Environment.GetEnvironmentVariable("Otp_Send_Message")!;

        if (Environment.GetEnvironmentVariable("ImageSize") == null) AppSettings.ImageSize = configuration["AppSettings:ImageSize"]!;
        else AppSettings.ImageSize = Environment.GetEnvironmentVariable("ImageSize")!;

        if (Environment.GetEnvironmentVariable("Decision") == null) AppSettings.Decision = configuration["AppSettings:Decision"]!;
        else AppSettings.Decision = Environment.GetEnvironmentVariable("Decision")!;

        AppSettings.ContentRoot = Path.GetFullPath("wwwroot");

        if (Environment.GetEnvironmentVariable("s3ApiHost") == null) AppSettings.s3ApiHost = configuration["AppSettings:s3ApiHost"]!;
        else AppSettings.s3ApiHost = Environment.GetEnvironmentVariable("s3ApiHost")!;

        if (Environment.GetEnvironmentVariable("s3Bucket") == null) AppSettings.s3Bucket = configuration["AppSettings:s3Bucket"]!;
        else AppSettings.s3Bucket = Environment.GetEnvironmentVariable("s3Bucket")!;

        if (Environment.GetEnvironmentVariable("s3AccessKey") == null) AppSettings.s3AccessKey = configuration["AppSettings:s3AccessKey"]!;
        else AppSettings.s3AccessKey = Environment.GetEnvironmentVariable("s3AccessKey")!;

        if (Environment.GetEnvironmentVariable("s3SecretKey") == null) AppSettings.s3SecretKey = configuration["AppSettings:s3SecretKey"]!;
        else AppSettings.s3SecretKey = Environment.GetEnvironmentVariable("s3SecretKey")!;

		AppSettings.JwtModel = new JwtModel();
        AppSettings.JwtModel.AccessTokenExpirationMinutes = 4320;
        AppSettings.JwtModel.RefreshTokenExpirationMinutes = 7200;
		if (Environment.GetEnvironmentVariable("jwtKey") == null) AppSettings.JwtModel.Key = configuration["Jwt:Key"]!;
		else AppSettings.JwtModel.Key = Environment.GetEnvironmentVariable("jwtKey")!;

		if (Environment.GetEnvironmentVariable("jwtIssuer") == null) AppSettings.JwtModel.Issuer = configuration["Jwt:Issuer"]!;
		else AppSettings.JwtModel.Issuer = Environment.GetEnvironmentVariable("jwtIssuer")!;

		if (Environment.GetEnvironmentVariable("jwtAudience") == null) AppSettings.JwtModel.Audience = configuration["Jwt:Audience"]!;
		else AppSettings.JwtModel.Audience = Environment.GetEnvironmentVariable("jwtAudience")!;

		if (Environment.GetEnvironmentVariable("jwtAccessTokenExpirationMinutes") == null) AppSettings.JwtModel.AccessTokenExpirationMinutes = Convert.ToInt32(configuration["Jwt:AccessTokenExpirationMinutes"]!);
		else AppSettings.JwtModel.AccessTokenExpirationMinutes = Convert.ToInt32(Environment.GetEnvironmentVariable("jwtAccessTokenExpirationMinutes")!);

		if (Environment.GetEnvironmentVariable("jwtRefreshTokenExpirationMinutes") == null) AppSettings.JwtModel.RefreshTokenExpirationMinutes = Convert.ToInt32(configuration["Jwt:AccessTokenExpirationMinutes"]!);
		else AppSettings.JwtModel.RefreshTokenExpirationMinutes = Convert.ToInt32(Environment.GetEnvironmentVariable("jwtRefreshTokenExpirationMinutes")!);

        if (Environment.GetEnvironmentVariable("sms_api") == null) AppSettings.sms_api = configuration["AppSettings:sms_api"]!;
        else AppSettings.sms_api = Environment.GetEnvironmentVariable("sms_api")!;

    }
}

