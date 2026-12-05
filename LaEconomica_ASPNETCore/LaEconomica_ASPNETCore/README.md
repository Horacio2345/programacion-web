# La Económica de Doña Martha — ASP.NET Core MVC

Proyecto académico creado desde cero con ASP.NET Core MVC (.NET 8). Incluye el laboratorio de infraestructura web avanzada.

## Requisitos
- .NET 8 SDK
- Visual Studio 2022 (carga de trabajo ASP.NET y desarrollo web) o Visual Studio Code

## Ejecutar
Desde la carpeta que contiene `LaEconomica.csproj`:

```bash
dotnet restore
dotnet run
```

Abre en el navegador la dirección HTTPS o HTTP que indique la consola.

## Rutas para comprobar
- `/` — página principal
- `/Productos` — catálogo
- `/promociones-del-mes` — ruta SEO personalizada mediante `[Route]`
- `/sitemap.xml` — sitemap XML generado dinámicamente

## Componentes del laboratorio
1. Middleware de monitoreo en `Program.cs`: registra método, ruta y duración de cada petición en milisegundos.
2. Sitemap dinámico en `Program.cs`: responde XML al solicitar `/sitemap.xml`.
3. Attribute Routing en `Controllers/ProductosController.cs`: define `/promociones-del-mes`.
4. Vista de ofertas en `Views/Productos/OfertasEspeciales.cshtml`.

## Datos
El catálogo utiliza una lista en memoria para que el proyecto pueda ejecutarse sin configurar una base de datos. Los productos son demostrativos.

## GitHub
Después de crear un repositorio vacío en GitHub, ejecuta:

```bash
git init
git add .
git commit -m "feat: implementacion de middleware de monitoreo y rutas seo"
git branch -M main
git remote add origin https://github.com/USUARIO/REPOSITORIO.git
git push -u origin main
```

Reemplaza la URL de ejemplo por la URL real de tu repositorio.

## Evidencias que debe capturar el estudiante
- Consola con registros `[MONITOR]` y tiempos reales.
- Navegador mostrando `/sitemap.xml`.
- Navegador mostrando `/promociones-del-mes`.
- Página del repositorio GitHub con los archivos y el commit.

Las capturas y el enlace de GitHub deben agregarse al informe después de ejecutar y publicar el proyecto. No se incluyen capturas simuladas.
