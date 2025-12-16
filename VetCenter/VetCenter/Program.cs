using VetCenter.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configurar conexión a la base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// 🔹 Registrar servicios
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // habilitar sesiones
builder.Services.AddHttpContextAccessor(); // para leer sesión en _Layout.cshtml

var app = builder.Build();

// --- INICIO DEL BLOQUE MÁGICO ---
// Esto crea la base de datos automáticamente al iniciar si no existe
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated(); 
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al crear la base de datos.");
    }
}
// --- FIN DEL BLOQUE MÁGICO ---

// ... el resto de tu código sigue igual (if (!app.Environment.IsDevelopment())...)

// 🔹 Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // ⚠️ Aquí se cargan los assets, revisa duplicados en wwwroot

app.UseRouting();

app.UseSession();       // usar sesiones aquí
app.UseAuthorization();

// 🔹 Ruta por defecto: ir al login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

app.Run();