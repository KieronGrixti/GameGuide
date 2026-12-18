using GameGuide.Web.Data;
using GameGuide.Web.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameGuide.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Inject DbContext into the services of our application
            builder.Services.AddDbContext<GameGuideDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("GameGuideDbConnectionString"))
                );

            // Inject Identity (users, passwords and sign-in cookies) into the services of our application
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<GameGuideDbContext>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";

                // For the API (/api/...), reply 401 Unauthorized with a message instead of redirecting to the login page
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return context.Response.WriteAsJsonAsync(new { error = "You must be signed in. The session cookie is missing or invalid." });
                    }
                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });

            // Inject CloudinaryImageRepository into the services of our application
            builder.Services.AddScoped<IImageRepository, CloudinaryImageRepository>();

            // Inject CodexRepository into the services of our application
            builder.Services.AddScoped<ICodexRepository, CodexRepository>();

            // Inject GameCheckRepository into the services of our application
            builder.Services.AddScoped<IGameCheckRepository, GameCheckRepository>();

            var app = builder.Build();

            // Seed the two test accounts (emails and passwords come from User Secrets)
            using (var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                foreach (var account in builder.Configuration.GetSection("TestAccounts").GetChildren())
                {
                    var email = account["Email"];
                    var password = account["Password"];

                    if (userManager.FindByEmailAsync(email).Result == null)
                    {
                        var user = new IdentityUser { UserName = email, Email = email };
                        var result = userManager.CreateAsync(user, password).Result;
                        if (!result.Succeeded)
                            throw new Exception("Could not create test account " + email);
                    }
                }
            }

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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
