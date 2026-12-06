using BezanBebinApi.Core.GlobalService;
using BezanBebinApi.Core.GlobalService.Contract;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using BezanBebinApi.DAL;

namespace BezanBebinApi.IocLayer
{
    public static class ServicesDependency
    {
        public static void AddServicesDependency(this IServiceCollection services)
        {
            services.AddTransient<ISMSService, SMSService>();
            services.AddTransient<IEmailService, EmailService>();
            //services.AddTransient<IS3Service, S3Service>();
            //services.AddTransient<IS3ServiceAws, S3ServiceAws>();           
            //services.AddTransient<IDamageWaiverService, DamageWaiverService>();           
        }
    }
}
