using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using List_10.Data;
using List_10.Models;

namespace List_10.Controllers
{
    public class StoreController : Controller
    {
        private readonly StoreDbContext _context;
        public StoreController(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var categories = await _context.Categories.ToListAsync();
            var articlesQuery = _context.Articles.AsQueryable();

            if(id != null)
            {
                articlesQuery = articlesQuery.Where(a => a.CategoryId == id);
            }

            var model = new StoreViewModel
            {
                Categories = categories,
                Articles = articlesQuery.ToList(),
                SelectedCategoryId = id
            };

            return View(model);
        }
    }
}
