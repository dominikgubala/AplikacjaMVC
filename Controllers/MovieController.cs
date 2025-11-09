using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AplikacjaMVC.Models;
using AplikacjaMVC.Data;

namespace AplikacjaMVC.Controllers;

public class MovieController : Controller
{
    private readonly AppDbContext _context;

        public MovieController()
        {
            _context = new AppDbContext();
        }

        // Wyświetlanie listy filmów
        public IActionResult Index()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }

        // Wyświetlanie formularza dodawania nowego filmu
        public IActionResult AddMovieView()
        {
            return View();
        }

        // Obsługa wysłania formularza (POST)
        [HttpPost]
        public IActionResult AddMovieView(MovieModel movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();
                return RedirectToAction("Index"); // powrót do listy filmów
            }

            return View(movie);
        }
}
