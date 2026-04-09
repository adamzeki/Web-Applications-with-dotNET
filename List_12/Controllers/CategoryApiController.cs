using List_12.Repositories;
using List_12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace List_12.Controllers
{
    [Route("api/category")]
    [ApiController]
    public class CategoryApiController : ControllerBase
    {
        private readonly ICategoryRepository _catRepo;
        public CategoryApiController(ICategoryRepository repo)
        {
            _catRepo = repo;
        }
        [HttpGet]
        public IEnumerable<Category> Get() => _catRepo.Categories;
        [HttpGet("{id}")]
        public Category? Get(int id) => _catRepo[id];
        [HttpPost]
        public Category Post([FromBody] Category category)
        {
            category.Id = 0;
            _catRepo.AddCategory(category);
            return category;
        }
        [HttpPut]
        public Category Put([FromBody] Category category) => _catRepo.UpdateCategory(category);
        [HttpDelete("{id}")]
        public void Delete(int id) => _catRepo.DeleteCategory(id);
    }
}
