using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using List_12.Data;
using List_12.Models;

namespace List_12.Pages.Store
{
    public class IndexModel : PageModel
    {
        private readonly StoreDbContext _context;

        public IndexModel(StoreDbContext context)
        {
            _context = context;
        }

        public IList<Category> Categories { get; set; } = default!;
        public IList<Article> Articles { get; set; } = default!;

        [BindProperty(SupportsGet = true, Name = "id")]
        public int? SelectedCategoryId { get; set; }
        public int PageSize { get; set; } = 3;

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            var articlesQuery = _context.Articles.AsQueryable();

            if (SelectedCategoryId != null)
            {
                articlesQuery = articlesQuery.Where(a => a.CategoryId == SelectedCategoryId);
            }

            Articles = await articlesQuery.Take(PageSize).ToListAsync();
        }

        public IActionResult OnPostAddToCart(int articleId)
        {
            if (User.IsInRole("Admin"))
            {
                return Forbid();
            }
            string cookieKey = "article" + articleId;
            int quantity = 0;

            string? cookieValue = Request.Cookies[cookieKey];
            if (!string.IsNullOrEmpty(cookieValue))
            {
                int.TryParse(cookieValue, out quantity);
            }

            quantity++;

            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(7),
                HttpOnly = true,
                IsEssential = true
            };

            Response.Cookies.Append(cookieKey, quantity.ToString(), options);

            return RedirectToPage("Index", new { id = SelectedCategoryId });
        }
    }
}