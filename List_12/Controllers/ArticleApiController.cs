using List_12.Repositories;
using List_12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace List_12.Controllers
{
    [Route("api/article")]
    [ApiController]
    public class ArticleApiController : ControllerBase
    {
        private readonly IArticleRepository _artRepo;
        private readonly ICategoryRepository _catRepo;
        public ArticleApiController(IArticleRepository artRepo, ICategoryRepository catRepo)
        {
            _artRepo = artRepo;
            _catRepo = catRepo;
        }
        [HttpGet]
        public IEnumerable<Article> Get() => _artRepo.Articles;
        [HttpGet("lazy")]
        public IActionResult GetBatch([FromQuery] int skip, [FromQuery] int take, [FromQuery] int? categoryId)
        {
            var query = _artRepo.Articles;
            if (categoryId.HasValue)
            {
                query = query.Where(a => a.CategoryId == categoryId);
            }

            var result = query
                .Skip(skip)
                .Take(take)
                .Select(a => new
                {
                    id = a.Id,
                    name = a.Name,
                    price = a.Price,
                    imagePath = a.ImagePath ?? "/images/missing.jpg" // additional null proofing
                })
                .ToList();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public Article? Get(int id) => _artRepo[id];
        [HttpPost]
        public Article? Post([FromBody] Article article) // actionresult so we can return badrequest
        {
            if (_catRepo[article.CategoryId] == null)
            {
                return null;
            }
            article.Id = 0; // to ensure EF assigns autoincrement value
            article.ImagePath = "/images/missing.jpg";
            article.Category = null; // the db will create the relationship based on CategoryId
            _artRepo.AddArticle(article);
            return article;
        }
        [HttpPut]
        public Article? Put([FromBody] Article article)
        {
            Article? existingArticle = _artRepo[article.Id];
            if(existingArticle == null)
            {
                return new Article { Id = 420 };
            }
            if(_catRepo[article.CategoryId] == null)
            {
                return new Article { Id = 69 };
            }

            existingArticle.Name = article.Name;
            existingArticle.Price = article.Price;
            existingArticle.CategoryId = article.CategoryId;

            // images cant be updated

            _artRepo.UpdateArticle(existingArticle);

            return existingArticle;
        }
        [HttpDelete("{id}")]
        public void Delete(int id) => _artRepo.DeleteArticle(id);
    }
}
