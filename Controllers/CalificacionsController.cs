// CalificacionsController.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CINEE.Data;
using CINEE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace CINEE.Controllers
{
    public class CalificacionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CalificacionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 🔒 Solo Admin y User pueden ver la tabla de calificaciones
        [Authorize(Roles = "Admin,User")]
        public IActionResult Index()
        {
            var peliculas = _context.Peliculas
                .Include(p => p.Calificaciones)
                .ToList();

            return View(peliculas);
        }

        // 🌟 Acción para votar
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Votar([FromBody] VotoViewModel voto)
        {
            if (voto == null || voto.Puntuacion < 1 || voto.Puntuacion > 5)
                return Json(new { mensaje = "Voto inválido" });

            string? userId = null;

            if (User.Identity?.IsAuthenticated ?? false)
            {
                var user = await _userManager.GetUserAsync(User);
                userId = user?.Id;
            }

            if (userId != null)
            {
                var yaVoto = await _context.Calificaciones
                    .FirstOrDefaultAsync(c => c.PeliculaId == voto.PeliculaId && c.UserId == userId);

                if (yaVoto != null)
                {
                    yaVoto.Puntuacion = voto.Puntuacion;
                    yaVoto.Fecha = DateTime.Now;
                    _context.Update(yaVoto);
                    await _context.SaveChangesAsync();

                    return Json(new { mensaje = "Voto actualizado", top5 = GetTop5Data() });
                }
            }

            var calificacion = new Calificacion
            {
                PeliculaId = voto.PeliculaId,
                Puntuacion = voto.Puntuacion,
                Fecha = DateTime.Now,
                UserId = userId
            };

            _context.Calificaciones.Add(calificacion);
            await _context.SaveChangesAsync();

            return Json(new { mensaje = "Voto registrado", top5 = GetTop5Data() });
        }

        // 📊 Endpoint para el Top 5 (AJAX)
        [HttpGet]
        public IActionResult GetTop5()
        {
            return Json(GetTop5Data());
        }

        // 🔧 Método privado que arma el Top 5
        private object GetTop5Data()
        {
            var top5 = _context.Peliculas
                .Include(p => p.Calificaciones)
                .Where(p => p.Calificaciones.Any())
                .Select(p => new
                {
                    titulo = p.Titulo,
                    promedio = Math.Round(p.Calificaciones.Average(c => c.Puntuacion), 2)
                })
                .OrderByDescending(p => p.promedio)
                .Take(5)
                .ToList();

            return top5;
        }
    }

    public class VotoViewModel
    {
        public int PeliculaId { get; set; }
        public int Puntuacion { get; set; }
    }
}
