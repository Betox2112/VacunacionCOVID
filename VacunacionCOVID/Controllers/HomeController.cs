using Microsoft.AspNetCore.Mvc;
using VacunacionCOVID.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace VacunacionCOVID.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.Personas = await _context.Personas.CountAsync();
                ViewBag.Vacunas = await _context.TipoVacunas.CountAsync();
                ViewBag.Sintomas = await _context.Sintomas.CountAsync();

                return View();
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
