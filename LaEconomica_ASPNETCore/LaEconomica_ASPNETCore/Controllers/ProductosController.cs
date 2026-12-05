using LaEconomica.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaEconomica.Controllers;

public class ProductosController : Controller
{
    // Datos demostrativos en memoria para iniciar el proyecto sin base de datos.
    private static readonly List<Producto> Productos = new()
    {
        new Producto { Id = 1, Nombre = "Arroz", Descripcion = "Arroz de primera calidad, bolsa de 1 kg.", Precio = 8.50m, EnOferta = true },
        new Producto { Id = 2, Nombre = "Azúcar", Descripcion = "Azúcar blanca, bolsa de 1 kg.", Precio = 7.00m, EnOferta = true },
        new Producto { Id = 3, Nombre = "Aceite", Descripcion = "Aceite vegetal, botella de 900 ml.", Precio = 16.50m, EnOferta = true },
        new Producto { Id = 4, Nombre = "Fideos", Descripcion = "Fideos para la mesa familiar, paquete de 400 g.", Precio = 5.50m, EnOferta = false }
    };

    public IActionResult Index()
    {
        return View(Productos);
    }

    // 3. RUTA SEO-FRIENDLY MEDIANTE ATTRIBUTE ROUTING.
    [Route("/promociones-del-mes")]
    [HttpGet]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los clientes de La Económica.";
        var ofertas = Productos.Where(p => p.EnOferta).ToList();
        return View(ofertas);
    }
}
