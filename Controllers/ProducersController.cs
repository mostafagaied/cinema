using CinemaManager_Mostafa.Models.Cinema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CinemaManager_Mostafa.Controllers
{
    public class ProducersController : Controller
    {
        private readonly CinemaDbContext _context;

        public ProducersController(CinemaDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            return View(_context.Producers.ToList());
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producer producer)
        {
            if (!ModelState.IsValid) return View(producer);

            _context.Producers.Add(producer);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // EDIT (GET)
        public IActionResult Edit(int id)
        {
            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Producer producer)
        {
            if (!ModelState.IsValid) return View(producer);

            _context.Producers.Update(producer);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET)
        public IActionResult Delete(int id)
        {
            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producer = _context.Producers.Find(id);
            if (producer != null)
            {
                _context.Producers.Remove(producer);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // INCLUDE VERSION
        public IActionResult ProdsAndTheirMovies()
        {
            var data = _context.Producers
                .Include(p => p.Movies)
                .ToList();

            return View(data);
        }

        // JOIN + VIEWMODEL VERSION
        public IActionResult ProdsAndTheirMovies_UsingModel()
        {
            var result = from p in _context.Producers
                         join m in _context.Movies
                         on p.Id equals m.ProducerId
                         select new ProdMovie
                         {
                             pName = p.Name,
                             pNat = p.Nationality,
                             mTitle = m.Title,
                             mGenre = m.Genre
                         };

            return View(result.ToList());
        }
    }
}