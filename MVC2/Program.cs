using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC2.Models.Database;
using MVC2.Models.Entities;

namespace MVC2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options
                .UseSqlServer(connectionString);
            });


            // need it for userManager and signInManager and roleManager and other identity services 
            builder.Services
                .AddIdentity<AppUser, IdentityRole<int>>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            
                

            var app = builder.Build();
            app.UseSession();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }


            //app.Use(async (context, next) =>
            //{
            //    var currentTime = DateTime.Now;
            //    context.Response.Headers.Append("X-Current-Time", currentTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //    await next.Invoke();
            //});

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.Map("/Edit", async cntxt =>
            {
                cntxt.Run(async context =>
                {
                    await context.Response.WriteAsync("Edit Page from Map");
                });
            });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            #region Run or Terminator Middleware Task
            // this middleware is a terminator so when activate it doesn't open the home page
            // cuz finish it's task and short circuit 

            //app.Run(async cntxt =>
            //{
            //    if (cntxt.Request.Path == "/Edit")
            //    {
            //        await cntxt.Response.WriteAsync("Edit Page from Middleware");
            //    }
            //    else
            //        await cntxt.Response.WriteAsync("Hey Middlewareee");
            //});
            #endregion


            app.Run();
        }
    }
}
