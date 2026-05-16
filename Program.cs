using C26993_PrimerExamen.Data;
using C26993_PrimerExamen.CapaDatos;      
using C26993_PrimerExamen.CapaNegocios;  
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agregar controladores y vistas
builder.Services.AddControllersWithViews();

// Registrar el contexto de base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//  REGISTRAR LA INYECCIÓN DE DEPENDENCIAS (estas dos líneas son muy importantes)
builder.Services.AddScoped<IRepositorioMesa, RepositorioMesa>();
builder.Services.AddScoped<ServicioMesa>();

var app = builder.Build();

// Configurar pipeline de HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();