using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Registrar MVC (controladores y vistas).
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configuración básica del entorno.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// 1. MIDDLEWARE DE MONITOREO DE RENDIMIENTO.
// Mide el tiempo total que tarda en completarse cada petición HTTP.
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();

    context.Response.Headers["X-Server-Performance"] = "Tracking";

    try
    {
        await next();
    }
    finally
    {
        timer.Stop();

        Console.WriteLine(
            $"[MONITOR] {context.Request.Method} " +
            $"{context.Request.Path} - {timer.ElapsedMilliseconds}ms");
    }
});

// 2. SITEMAP DINÁMICO.
// Se genera al solicitar /sitemap.xml; no requiere un archivo físico.
app.Map("/sitemap.xml", sitemap =>
{
    sitemap.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "application/xml; charset=utf-8";

        var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
        var xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
  <url>
    <loc>{baseUrl}/</loc>
    <priority>1.0</priority>
  </url>
  <url>
    <loc>{baseUrl}/Productos</loc>
    <priority>0.8</priority>
  </url>
  <url>
    <loc>{baseUrl}/promociones-del-mes</loc>
    <priority>0.9</priority>
  </url>
</urlset>";

        await context.Response.WriteAsync(xml);
    });
});

// Archivos estáticos: CSS, imágenes y JavaScript.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Rutas MVC convencionales para Home y Productos.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
