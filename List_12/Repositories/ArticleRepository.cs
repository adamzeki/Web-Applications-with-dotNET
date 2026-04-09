using System.Diagnostics;
using List_12.Data;
using List_12.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;


namespace List_12.Repositories
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly StoreDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ArticleRepository(StoreDbContext context, IWebHostEnvironment _hostEnvironment) 
        {
            _context = context;
        }

        public IEnumerable<Article> Articles => _context.Articles
            .Include(a => a.Category)
            .ToList();
        public Article? this[int id] => _context.Articles
            .Include(a => a.Category)
            .FirstOrDefault(a => a.Id == id);
        public Article AddArticle(Article article)
        {
            _context.Articles.Add(article);
            _context.SaveChanges();
            return article;
        }
        public Article UpdateArticle(Article article)
        {
            _context.Articles.Update(article);
            _context.SaveChanges();
            return article;
        }
        public void DeleteArticle(int id)
        {
            var article = _context.Articles.Find(id);
            if (article != null)
            {
                string delPath = article.ImagePath;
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

                _context.Articles.Remove(article);
                _context.SaveChanges();
            }
        }
        public Article? GetNextArticle(int id)
        {
            return _context.Articles
                .Where(a => a.Id > id)
                .OrderBy(a => a.Id)
                .FirstOrDefault();
        }
        public Article? GetPrevArticle(int id)
        {
            return _context.Articles
                .Where(a => a.Id < id)
                .OrderByDescending(a => a.Id)
                .FirstOrDefault();
        }
    }
}
