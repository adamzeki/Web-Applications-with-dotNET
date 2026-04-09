using List_12.Models;

namespace List_12.Repositories
{
    public interface IArticleRepository
    {
        IEnumerable<Article> Articles { get; }
        Article? this[int id] { get; }
        Article AddArticle(Article article);
        Article UpdateArticle(Article article);
        void DeleteArticle(int id);
        Article? GetNextArticle(int id);
        Article? GetPrevArticle(int id);
    }
}
