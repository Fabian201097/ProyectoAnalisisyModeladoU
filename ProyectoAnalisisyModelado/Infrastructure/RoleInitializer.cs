using Microsoft.AspNetCore.Identity;

namespace ProyectoAnalisisyModelado.Infrastructure
{
    public static class RoleInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Cliente", "Administrador", "Colaborador" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"No se pudo crear el rol {role}: " +
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            
            var adminEmail = configuration["BootstrapAdmin:Email"];
            var adminPassword = configuration["BootstrapAdmin:Password"];
            if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            {
                var admin = await userManager.FindByEmailAsync(adminEmail);
                if (admin == null)
                {
                    admin = new IdentityUser
                    {
                        UserName = adminEmail.Trim(),
                        Email = adminEmail.Trim(),
                        EmailConfirmed = true
                    };
                    var createResult = await userManager.CreateAsync(admin, adminPassword);
                    if (!createResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "No se pudo crear el administrador inicial: " +
                            string.Join("; ", createResult.Errors.Select(e => e.Description)));
                    }
                }

                if (!await userManager.IsInRoleAsync(admin, "Administrador"))
                {
                    var roleResult = await userManager.AddToRoleAsync(admin, "Administrador");
                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException("No se pudo asignar el rol Administrador.");
                    }
                }
            }
        }
    }
}
