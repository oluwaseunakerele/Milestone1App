using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Milestone1App.Data;
using Milestone1App.Models;
using Milestone1App.Services;

namespace Milestone1App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC views
            builder.Services.AddControllersWithViews();

            // Also enable plain controllers for API endpoints
            builder.Services.AddControllers();

            // Game service uses DbContext, so register as scoped
            builder.Services.AddScoped<IGameService, GameService>();

            // EF Core DbContext
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DockerConnection")));

            // Session support
            builder.Services.AddSession();

            // Password hasher
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            var app = builder.Build();

            // Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseAuthorization();

            // Map attribute routed API controllers like GameApiController
            app.MapControllers();

            // Default MVC route for normal pages
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
