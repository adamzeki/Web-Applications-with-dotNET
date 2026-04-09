using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using List_12.Data;
using List_12.Models;

namespace List_12.Pages.Store
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly StoreDbContext _context;

        public CheckoutModel(StoreDbContext context)
        {
            _context = context;
        }

        public class OrderInputModel
        {
            [Required(ErrorMessage = "Imiê jest wymagane")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "Nazwisko jest wymagane")]
            public string LastName { get; set; }

            [Required(ErrorMessage = "Adres jest wymagany")]
            public string Address { get; set; }

            [Required(ErrorMessage = "Miasto jest wymagane")]
            public string City { get; set; }

            [Required(ErrorMessage = "Kod pocztowy jest wymagany")]
            public string ZipCode { get; set; }

            [Required(ErrorMessage = "Wybierz metodê p³atnoœci")]
            public string PaymentMethod { get; set; }
        }

        public class CartItem
        {
            public Article Article { get; set; }
            public int Quantity { get; set; }
            public float TotalPrice => Article.Price * Quantity;
        }

        [BindProperty]
        public OrderInputModel OrderInput { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public float TotalValue { get; private set; }

        public SelectList PaymentMethods { get; } = new SelectList(new[]
        {
            "Karta kredytowa", "BLIK", "Przelew tradycyjny", "PayPal"
        });

        public void OnGet()
        {
            if (User.IsInRole("Admin")) Response.Redirect("/Index");
            LoadCart();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadCart(); 
                return Page();
            }

            TempData["OrderDetails"] = JsonSerializer.Serialize(OrderInput);
            TempData["OrderTotal"] = LoadTotalValue().ToString("C");

            foreach (var key in Request.Cookies.Keys)
            {
                if (key.StartsWith("article"))
                {
                    Response.Cookies.Delete(key);
                }
            }

            return RedirectToPage("OrderConfirmation");
        }

        private void LoadCart()
        {
            CartItems = new List<CartItem>();
            TotalValue = 0;

            foreach (var key in Request.Cookies.Keys)
            {
                if (key.StartsWith("article") && int.TryParse(key.Substring(7), out int id))
                {
                    var article = _context.Articles.Find(id);
                    if (article != null && int.TryParse(Request.Cookies[key], out int quantity))
                    {
                        var item = new CartItem { Article = article, Quantity = quantity };
                        CartItems.Add(item);
                        TotalValue += item.TotalPrice;
                    }
                }
            }
        }

        private float LoadTotalValue()
        {
            float total = 0;
            foreach (var key in Request.Cookies.Keys)
            {
                if (key.StartsWith("article") && int.TryParse(key.Substring(7), out int id))
                {
                    var article = _context.Articles.Find(id);
                    if (article != null && int.TryParse(Request.Cookies[key], out int quantity))
                    {
                        total += article.Price * quantity;
                    }
                }
            }
            return total;
        }
    }
}