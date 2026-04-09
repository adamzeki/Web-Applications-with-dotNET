using List_12.Models;

namespace List_12.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> Categories { get; }
        Category? this[int id] { get; }
        Category AddCategory(Category category);
        Category UpdateCategory(Category category);
        void DeleteCategory(int id);
    }
}
