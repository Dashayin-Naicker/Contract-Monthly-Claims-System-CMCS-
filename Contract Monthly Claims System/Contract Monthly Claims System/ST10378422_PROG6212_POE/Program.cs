using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ST10378422_PROG6212_POE.Controllers;
using ST10378422_PROG6212_POE.Data;
using ST10378422_PROG6212_POE.Interface;
using ST10378422_PROG6212_POE.Services;

namespace ST10378422_PROG6212_POE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ContractClaimsContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ContractClaims")));

            // Add authentication services
            builder.Services.AddAuthentication("MyCookieAuthenticationScheme")
                            .AddCookie("MyCookieAuthenticationScheme", options =>
                            {
                                options.LoginPath = "/Account/Login";
                                options.AccessDeniedPath = "/Account/AccessDenied";
                            });

            // Add authorization services
            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IClaimApprovalValidator, ClaimApprovalValidator>();
            builder.Services.AddHostedService<ClaimProcessingService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Add authentication and authorization middleware
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
