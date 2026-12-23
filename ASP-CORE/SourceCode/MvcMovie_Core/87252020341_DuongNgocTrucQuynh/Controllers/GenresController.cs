#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _87252020341_DuongNgocTrucQuynh.Data;
using _87252020341_DuongNgocTrucQuynh.Models;

namespace _87252020341_DuongNgocTrucQuynh.Controllers
{
    public class GenresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GenresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Genres
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchString,
            string? movieStatus,
            string? sortOrder)
        {
            var genres = _context.Genres
                .AsNoTracking()
                .AsQueryable();

            // Tim kiem theo ten the loai
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                genres = genres.Where(g =>
                    g.Name.Contains(searchString));
            }

            // Loc the loai da co phim
            if (movieStatus == "hasMovies")
            {
                genres = genres.Where(g =>
                    _context.Movies.Any(m =>
                        m.GenreID == g.ID));
            }

            // Loc the loai chua co phim
            else if (movieStatus == "noMovies")
            {
                genres = genres.Where(g =>
                    !_context.Movies.Any(m =>
                        m.GenreID == g.ID));
            }

            // Sap xep theo ten the loai
            genres = sortOrder == "titleDesc"
                ? genres.OrderByDescending(g => g.Name)
                : genres.OrderBy(g => g.Name);

            // Thong ke so luong phim theo the loai
            ViewBag.MovieCounts = await _context.Movies
                .Where(m => m.GenreID.HasValue)
                .GroupBy(m => m.GenreID.Value)
                .Select(g => new
                {
                    GenreId = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(
                    g => g.GenreId,
                    g => g.Count);

            // Giu lai cac tieu chi da chon
            ViewBag.SearchString = searchString;
            ViewBag.MovieStatus = movieStatus;
            ViewBag.SortOrder = sortOrder;

            return View(await genres.ToListAsync());
        }

        // GET: Genres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres
                .FirstOrDefaultAsync(m => m.ID == id);

            if (genre == null)
            {
                return NotFound();
            }

            return View(genre);
        }

        // GET: Genres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ID,Name")] Genre genre)
        {
            if (ModelState.IsValid)
            {
                _context.Add(genre);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(genre);
        }

        // GET: Genres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres.FindAsync(id);

            if (genre == null)
            {
                return NotFound();
            }

            return View(genre);
        }

        // POST: Genres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ID,Name")] Genre genre)
        {
            if (id != genre.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(genre);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GenreExists(genre.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(genre);
        }

        // GET: Genres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres
                .FirstOrDefaultAsync(m => m.ID == id);

            if (genre == null)
            {
                return NotFound();
            }

            return View(genre);
        }

        // POST: Genres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genres.FindAsync(id);

            if (genre != null)
            {
                _context.Genres.Remove(genre);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool GenreExists(int id)
        {
            return _context.Genres.Any(e => e.ID == id);
        }
    }
}