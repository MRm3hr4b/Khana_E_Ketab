using Khana_E_Ketab.Data;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var books = _db.Books
            .Where(x => x.IsPublished == true)
            .ToList();

        return View(books);
    }
    public IActionResult Detail(int id)
    {
        var book = _db.Books.FirstOrDefault(x => x.Id == id && x.IsPublished == true);

        if (book == null)
            return NotFound();

        return View(book);
    }
}