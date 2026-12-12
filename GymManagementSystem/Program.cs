using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository,MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService,MemberService>();

            builder.Services.AddDbContext<GymDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
