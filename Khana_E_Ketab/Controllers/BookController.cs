using Khana_E_Ketab.Data;
using Khana_E_Ketab.Models;
using Microsoft.AspNetCore.Mvc;

namespace Khana_E_Ketab.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public BookController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // =========================
        // INDEX
        // =========================

        public IActionResult Index()
        {
            var books = _db.Books.ToList();
            return View(books);
        }

        // =========================
        // DETAIL
        // =========================

        public IActionResult Detail(int id)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // =========================
        // CREATE
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book model, IFormFile CoverImage, IFormFile BookFile)
        {
            if (ModelState.IsValid)
            {
                string uploadPath = Path.Combine(_env.WebRootPath, "uploads/books");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Cover Image Upload
                if (CoverImage != null && CoverImage.Length > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(CoverImage.FileName);

                    string fullPath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await CoverImage.CopyToAsync(stream);

                    model.CoverImageUrl = "/uploads/books/" + fileName;
                }

                // Book File Upload
                if (BookFile != null && BookFile.Length > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(BookFile.FileName);

                    string fullPath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await BookFile.CopyToAsync(stream);

                    model.BookFileUrl = "/uploads/books/" + fileName;
                }

                model.CreatedAt = DateTime.UtcNow;

                _db.Books.Add(model);
                await _db.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View("Index", _db.Books.ToList());
        }

        // =========================
        // EDIT GET
        // =========================

        public IActionResult Edit(int id)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // =========================
        // EDIT POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Book model, IFormFile CoverImage, IFormFile BookFile)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == model.Id);

            if (book == null)
                return NotFound();

            string uploadPath = Path.Combine(_env.WebRootPath, "uploads/books");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            book.Title = model.Title;
            book.Author = model.Author;
            book.ISBN = model.ISBN;
            book.Description = model.Description;
            book.Price = model.Price;
            book.PublishedDate = model.PublishedDate;

            // Update Cover Image if new uploaded
            if (CoverImage != null && CoverImage.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(CoverImage.FileName);
                string fullPath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await CoverImage.CopyToAsync(stream);

                book.CoverImageUrl = "/uploads/books/" + fileName;
            }

            // Update Book File if new uploaded
            if (BookFile != null && BookFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(BookFile.FileName);
                string fullPath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await BookFile.CopyToAsync(stream);

                book.BookFileUrl = "/uploads/books/" + fileName;
            }

            _db.Books.Update(book);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DELETE
        // =========================

        public IActionResult Delete(int id)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();

            _db.Books.Remove(book);
            _db.SaveChanges();

            
            return RedirectToAction(nameof(Index));
        }
        // =========================
        // PUBLISH BOOK
        // =========================

        public async Task<IActionResult> Publish(int id)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();

            book.IsPublished = true;

            _db.Books.Update(book);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}