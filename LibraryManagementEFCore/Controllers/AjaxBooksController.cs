using LibraryManagementEFCore.Models;
using LibraryManagementEFCore.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementEFCore.Controllers
{
    public class AjaxBooksController : Controller
    {
        private readonly IBookRepository _bookRepository;

        public AjaxBooksController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _bookRepository.GetBooksWithDetailsAsync();

            var result = books.Select(b => new
            {
                b.BookID,
                b.Title,
                AuthorName = b.Author != null ? b.Author.Name : "No Author",
                Genres = b.Genres != null
                    ? string.Join(", ", b.Genres.Select(g => g.Name))
                    : "No Genre"
            });

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(Book book)
        {
            try
            {
                await _bookRepository.AddAsync(book);
                await _bookRepository.SaveAsync();

                return Json(new
                {
                    success = true,
                    message = "Book added successfully"
                });
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Error while adding book"
                });
            }
        }
    }
}