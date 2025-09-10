using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using TiendaDeRopa;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Conexión a MySQL usando Pomelo
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                new MySqlServerVersion(new Version(10, 4, 32))
            ));

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();
        builder.Services.AddSession();
        builder.Services.AddControllersWithViews();
        builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Account/AccesoDenegado";
});

        var app = builder.Build();

        async Task InicializarRolesYUsuarioAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Trabajador", "Cliente" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminEmail = "allancastellano@gmail.com";
var adminUserName = "allan";
var adminPassword = "123Qwe.";

var existingUser = await userManager.FindByEmailAsync(adminEmail);
if (existingUser != null)
{
    await userManager.DeleteAsync(existingUser); // Elimina si fue creado mal
}

var adminUser = new ApplicationUser
{
    UserName = adminUserName,
    Email = adminEmail,
    EmailConfirmed = true
};

var result = await userManager.CreateAsync(adminUser, adminPassword);
if (result.Succeeded)
{
    await userManager.AddToRoleAsync(adminUser, "Admin");
}
if (result.Succeeded)
{
    Console.WriteLine("✅ Usuario 'allan' creado correctamente con rol Admin.");
}
else
{
    Console.WriteLine("❌ Error al crear el usuario:");
    foreach (var error in result.Errors)
        Console.WriteLine($"- {error.Description}");
}

        }

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Database.Migrate(); // Aplica migraciones en MySQL
            InicializarRolesYUsuarioAdminAsync(scope.ServiceProvider).GetAwaiter().GetResult();
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseSession();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}