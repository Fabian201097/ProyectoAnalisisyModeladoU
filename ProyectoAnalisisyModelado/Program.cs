using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Infrastructure;
using ProyectoAnalisisyModelado.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<IdentityAppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuración de Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
	options.SignIn.RequireConfirmedAccount = false;

	options.Password.RequireDigit = true;
	options.Password.RequireLowercase = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<IdentityAppDbContext>();

// SCRUM-10: manejo de sesiones.
// ValidationInterval = 0 hace que Identity compare el SecurityStamp en cada petición,
// así "cerrar sesiones" (UpdateSecurityStamp) surte efecto de inmediato en los demás dispositivos.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
	options.ValidationInterval = TimeSpan.Zero;
});

// Sin esto, una sesión invalidada redirigía a /Identity/Account/Login (que no existe en este proyecto).
builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Cuenta/Login";
});

// SCRUM-9: el enlace para restablecer la contraseña vence a la hora y se envía por correo.
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
	options.TokenLifespan = TimeSpan.FromHours(1);
});
builder.Services.Configure<CorreoOptions>(builder.Configuration.GetSection("Correo"));
builder.Services.AddTransient<ICorreoSender, SmtpCorreoSender>();
builder.Services.AddScoped<FacturaPdfService>();
builder.Services.AddScoped<PagoSandboxService>();

QuestPDF.Settings.License = LicenseType.Community;


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	await ProyectoAnalisisyModelado.Infrastructure.RoleInitializer
		.InitializeAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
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