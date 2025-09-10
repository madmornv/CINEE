using System.Diagnostics;
using CINEE.Data;
using CINEE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CINEE.Controllers
{
    
    public class HomeController(ILogger<HomeController> logger, ApplicationDbContext context) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly ApplicationDbContext _context = context;

        public IActionResult Index(string? search, string? genero)
        {
            // Obtener todos los géneros distintos para el filtro
            var generos = _context.Peliculas
                .Select(p => p.Genero)
                .Distinct()
                .ToList();

            // Consulta base
            var peliculasQuery = _context.Peliculas
                .Include(p => p.Calificaciones)
                .AsQueryable();

            // Filtro por nombre
            if (!string.IsNullOrEmpty(search))
                peliculasQuery = peliculasQuery.Where(p => p.Titulo.Contains(search));

            // Filtro por género
            if (!string.IsNullOrEmpty(genero))
                peliculasQuery = peliculasQuery.Where(p => p.Genero == genero);

            // Pasar géneros y películas a la vista usando ViewBag
            ViewBag.Generos = generos;
            return View(peliculasQuery.ToList());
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
}
