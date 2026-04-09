using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using List_12.Data;
using List_12.Models;

namespace List_12.Pages.Store
{
    public class CartModel : PageModel
    {
        private readonly StoreDbContext _context;

        public CartModel(StoreDbContext context)
        {
            _context = context;
        }

        public class CartItem
        {
            public Article Article { get; set; }
            public int Quantity { get; set; }
            public float TotalPrice => Article.Price * Quantity;
        }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public float TotalValue { get; private set; }

        public void OnGet()
        {
            if (User.IsInRole("Admin"))
            {
                Response.Redirect("/Index");
                return;
            }

            CartItems = new List<CartItem>();
            TotalValue = 0;

            foreach (var key in Request.Cookies.Keys)
            {
                if (key.StartsWith("article"))
                {
                    if (int.TryParse(key.Substring(7), out int id))
                    {
                        var article = _context.Articles.Find(id);
                        if (article != null)
                        {
                            if (int.TryParse(Request.Cookies[key], out int quantity))
                            {
                                var item = new CartItem
                                {
                                    Article = article,
                                    Quantity = quantity
                                };
                                CartItems.Add(item);
                                TotalValue += item.TotalPrice;
                            }
                        }
                        else
                        {
                            Response.Cookies.Delete(key);
                        }
                    }
                }
            }
        }

        public IActionResult OnGetIncrease(int id)
        {
            if (User.IsInRole("Admin")) return Forbid();
            UpdateCookie(id, 1);
            return RedirectToPage();
        }

        public IActionResult OnGetDecrease(int id)
        {
            if (User.IsInRole("Admin")) return Forbid();
            UpdateCookie(id, -1);
            return RedirectToPage();
        }

        public IActionResult OnGetRemove(int id)
        {
            if (User.IsInRole("Admin")) return Forbid();
            string key = "article" + id;
            Response.Cookies.Delete(key);
            return RedirectToPage();
        }

        private void UpdateCookie(int id, int change)
        {
            string key = "article" + id;
            int quantity = 0;

            string? cookieValue = Request.Cookies[key];
            if (!string.IsNullOrEmpty(cookieValue))
            {
                int.TryParse(cookieValue, out quantity);
            }

            quantity += change;

            if (quantity <= 0)
            {
                Response.Cookies.Delete(key);
            }
            else
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.UtcNow.AddDays(7),
                    HttpOnly = true,
                    IsEssential = true
                };
                Response.Cookies.Append(key, quantity.ToString(), options);
            }
        }
    }
}