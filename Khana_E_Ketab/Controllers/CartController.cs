using Newtonsoft.Json;
using Khana_E_Ketab.Data;
using Khana_E_Ketab.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Khana_E_Ketab.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            if (cartJson == null)
                return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(cartJson);
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart",
                JsonConvert.SerializeObject(cart));
        }

        // =========================
        // ADD TO CART
        // =========================

        public IActionResult Add(int bookId)
        {
            var book = _db.Books.FirstOrDefault(x => x.Id == bookId);

            if (book == null)
                return NotFound();

            var cart = GetCart();

            var existing = cart.FirstOrDefault(x => x.BookId == bookId);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    CoverImageUrl = book.CoverImageUrl,
                    Price = book.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index", "Cart");
        }

        // =========================
        // CART VIEW
        // =========================

        public IActionResult Index()
        {
            var cart = GetCart();

            ViewBag.TotalPrice = cart.Sum(x => x.Price * x.Quantity);

            return View(cart);
        }
        public IActionResult Remove(int bookId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.BookId == bookId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        public IActionResult UpdateQuantity(int bookId, int change)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.BookId == bookId);

            if (item != null)
            {
                item.Quantity += change;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index");

            ViewBag.TotalPrice = cart.Sum(x => x.Price * x.Quantity);

            return View(cart);
        }

    }
}