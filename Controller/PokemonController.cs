using Microsoft.AspNetCore.Mvc;
using PokeMVC.Services;

namespace PokeMVC.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokeService _poke;
        private const int DefaultPageSize = 20;

        public PokemonController(PokeService poke) => _poke = poke;

        public async Task<IActionResult> Index(int page = 1, int pageSize = DefaultPageSize)
        {
            var vm = await _poke.GetPageAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var detail = await _poke.GetDetailAsync(id);
            if (detail is null) return NotFound();
            return View(detail);
        }

        // ➜ Usado por el modal (devuelve HTML parcial)
        public async Task<IActionResult> DetailsPartial(int id)
        {
            var detail = await _poke.GetDetailAsync(id);
            if (detail is null) return Content("<p>No encontrado.</p>", "text/html");
            return PartialView("_DetailModalBody", detail);
        }
    }
}
