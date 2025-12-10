using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TalentoPlus.Web.Data;
using TalentoPlus.Web.Repository;
using TalentoPlus.Web.Repository.Interfaces;
using TalentoPlus.Web.Services;
using TalentoPlus.Web.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------------- DB Context ----------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------- Identity ----------------
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Redirección automática a LOGIN
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

// ---------------- Repositorios ----------------
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// ---------------- Servicios ----------------
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddHttpClient<IAiService, GeminiAiService>();

// ---------------- MVC ----------------
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---------------- Pipeline ----------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Autenticación y autorización obligatorios
app.UseAuthentication();
app.UseAuthorization();

// Ruta Default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ---- EPPlus License ----
OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("TalentoPlus");

// ---- Seed admin automatico ----
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedAdmin.SeedAsync(
        services.GetRequiredService<UserManager<IdentityUser>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>()
    );
}

app.Run();
