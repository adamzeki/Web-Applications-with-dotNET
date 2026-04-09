using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using List_12.Models;
using System.Diagnostics;
using List_12.Data;
using Microsoft.AspNetCore.Authorization;

namespace List_12.Pages.Articles
{
    [Authorize(Policy = "AdminOnly")]
    public class DeleteModel : PageModel
    {
        private readonly StoreDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public DeleteModel(StoreDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        [BindProperty]
        public Article Article { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Articles == null)
            {
                return NotFound();
            }

            var article = await _context.Articles
                .Include(a => a.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (article == null)
            {
                return NotFound();
            }
            else
            {
                Article = article;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null || _context.Articles == null)
            {
                return NotFound();
            }

            var article = await _context.Articles.FindAsync(id);

            if (article != null)
            {
                Article = article;

                string delPath = Article.ImagePath;
                if (!string.IsNullOrEmpty(delPath) && delPath != "/images/missing.jpg")
                {
                    string fullPath = Path.Combine(_hostEnvironment.WebRootPath, delPath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        try
                        {
                            System.IO.File.Delete(fullPath);
                        }
                        catch (IOException e)
                        {
                            Debug.WriteLine($"Error deleting file {delPath}: {e.Message}");
                        }
                    }
                }

                _context.Articles.Remove(Article);
                await _context.SaveChangesAsync();

                Response.Cookies.Delete("article" + id);
            }

            return RedirectToPage("./Index");
        }
    }
}