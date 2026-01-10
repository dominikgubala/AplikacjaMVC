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
                
                CreateTempMessage("Add", movie.Title);
                return RedirectToAction("Index"); // powrót do listy filmów
            }

            return View(movie);
        }

        public IActionResult EditMovieView(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        [HttpPost]
        public IActionResult EditMovieView(MovieModel movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            var existingMovie = _context.Movies.Find(movie.Id);
            if (existingMovie == null)
            {
                return NotFound();
            }

            existingMovie.Title = movie.Title;
            existingMovie.Year = movie.Year;
            existingMovie.Genre = movie.Genre;
            existingMovie.Duration = movie.Duration;
            existingMovie.Director = movie.Director;

            _context.SaveChanges();

            CreateTempMessage("Edit", movie.Title);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteMovieView(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie == null)
            {
                return NotFound();
            }

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            CreateTempMessage("Delete", movie.Title);
            return RedirectToAction("Index"); // powrót do listy filmów
        }

        private void CreateTempMessage(string? Type, string? Data)
        {
            var response = new ResponseModel();
            response.Type = Type;
            response.Data = Data;
            TempData["Message"] = response.ToJson();
        }
}
