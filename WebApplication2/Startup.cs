using Microsoft.Owin;
using Owin;
using Hangfire;
using Hangfire.SqlServer;
using System;

[assembly: OwinStartup(typeof(Eng360Web.App_Start.Startup))]

namespace Eng360Web.App_Start
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            GlobalConfiguration.Configuration
                .UseSqlServerStorage("HangfireConnection");

            app.UseHangfireServer();

            // 🚀 Expose Hangfire dashboard without auth
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new AllowAllDashboardAuthorizationFilter() }
            });


            // Remove old job and add recurring one
            //RecurringJob.RemoveIfExists("BirthdayReminderJob");

            RecurringJob.AddOrUpdate(
                "BirthdayReminderJob",
                () => MailService.SendBirthdayReminderToHR(),
                "0 8 * * *", 
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
                }
            );
        }
    }

    // 👇 Wide-open dashboard filter for staging only
    public class AllowAllDashboardAuthorizationFilter : Hangfire.Dashboard.IDashboardAuthorizationFilter
    {
        public bool Authorize(Hangfire.Dashboard.DashboardContext context) => true;
    }
}
