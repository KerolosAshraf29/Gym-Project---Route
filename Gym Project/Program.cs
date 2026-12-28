using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Profiles;
using Gym_Project.Reposotries.Classes;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Classes;
using Gym_Project.Services.Interfaces;
using Gym_Project.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using AppMailService = Gym_Project.Services.Interfaces.IMailService;

namespace Gym_Project
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Every page requires login unless the action has [AllowAnonymous]
            builder.Services.AddControllersWithViews(options =>
                options.Filters.Add(new AuthorizeFilter()));

            // Navigate ConnectionString -> AppSetting.Dev.Json
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Bind MailSettings options (password is overridden via user-secrets in Development)
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

            // Register ASP.NET Core Identity with EF Core stores & default token providers
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<GymDbContext>()
            .AddDefaultTokenProviders();

            // Reset links expire in 2 hours, as CheckYourInbox says (the default is 1 day)
            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
                options.TokenLifespan = TimeSpan.FromHours(2));

            // Configure auth cookie redirect paths & lifetime
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });

            // Add Service
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<AppMailService, MailService>();

            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile(new MappingProfile());
            });

            var app = builder.Build();

            #region Data Seeding
            // Braces dispose the scope (and its DbContext) as soon as seeding finishes
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();

                try
                {
                    var dbContext = services.GetRequiredService<GymDbContext>();
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                    // Apply pending migrations (including Identity tables), then seed domain & Identity data
                    await dbContext.Database.MigrateAsync();
                    await GymDbContextDataSeed.SeedAsync(dbContext);
                    await GymDbContextDataSeed.SeedIdentityAsync(userManager, roleManager, app.Configuration);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Startup migration/seeding failed.");
                    throw;
                }
            }
            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // Authentication must run before Authorization so the cookie populates User
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            await app.RunAsync();
        }
    }
}