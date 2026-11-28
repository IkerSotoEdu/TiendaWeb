using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Data;
using TiendaWeb.Models;

namespace TiendaWeb.Areas.Cliente.Controllers;

[Area("Cliente")]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _contexto;

    public HomeController(ApplicationDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IActionResult> Index()
    {
        var cervezas = await _contexto.Cervezas.Include(c => c.Estilo).ToListAsync();
        return View(cervezas);
    }

    public async Task<IActionResult> Detalles(int? id)
    {
        var cerveza = await _contexto.Cervezas
            .Include(c => c.Estilo)
            .FirstOrDefaultAsync(c => c.Id == id);
        return View(cerveza);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
