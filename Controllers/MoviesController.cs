using CinemaManager_Mostafa.Models.Cinema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CinemaManager_Mostafa.Controllers
{
    public class MoviesController : Controller
    {
        private readonly CinemaDbContext _context;

        public MoviesController(CinemaDbContext context)
        {
            _context = context;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = _context.Movies.Include(m => m.Producer);
            return View(await movies.ToListAsync());
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name");
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Genre,ProducerId")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
            return View(movie);
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
            return View(movie);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ProducerId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Movies.Any(e => e.Id == movie.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
            return View(movie);
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> MyMovies(int id)
        {
            var movies = _context.Movies
                .Include(m => m.Producer)
                .Where(m => m.ProducerId == id);

            return View(await movies.ToListAsync());
        }
        [HttpGet("Movies/SearchByTitle/{Critere}")]
        public async Task<IActionResult> SearchByTitle(string Critere)
        {
            var query = _context.Movies
                .Include(m => m.Producer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(Critere))
            {
                query = query.Where(m => m.Title.Contains(Critere));
            }

            return View("Index", await query.ToListAsync());
        }
        public IActionResult SearchBy2()
        {
            var genres = _context.Movies
                .Select(m => m.Genre)
                .Distinct()
                .ToList();

            ViewBag.Genres = new SelectList(genres);

            return View();
        }
        [HttpPost]
        public IActionResult SearchBy2(string genre, string title)
        {
            var movies = _context.Movies
                .Include(m => m.Producer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                movies = movies.Where(m => m.Title.Contains(title));
            }

            if (!string.IsNullOrEmpty(genre) && genre != "All")
            {
                movies = movies.Where(m => m.Genre == genre);
            }

            var genres = _context.Movies
                .Select(m => m.Genre)
                .Distinct()
                .ToList();

            ViewBag.Genres = new SelectList(genres);

            return View("Index", movies.ToList());
        }
        public async Task<IActionResult> SearchByGenre(string genre)
        {
            var query = _context.Movies
                .Include(m => m.Producer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(m => m.Genre.Contains(genre));
            }

            return View("Index", await query.ToListAsync());
        }

        // INCLUDE VERSION
        public async Task<IActionResult> MoviesAndTheirProds()
        {
            var data = _context.Movies.Include(m => m.Producer);
            return View(await data.ToListAsync());
        }

        // JOIN + VIEWMODEL VERSION
        public IActionResult MoviesAndTheirProds_UsingModel()
        {
            var result = from m in _context.Movies
                         join p in _context.Producers
                         on m.ProducerId equals p.Id
                         select new ProdMovie
                         {
                             mTitle = m.Title,
                             mGenre = m.Genre,
                             pName = p.Name,
                             pNat = p.Nationality
                         };

            return View(result.ToList());
        }
    }
}