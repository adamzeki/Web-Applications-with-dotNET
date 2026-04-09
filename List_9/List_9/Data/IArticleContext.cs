using List_9.Models.ViewModels;

namespace List_9.Data
{
    public interface IArticleContext
    {
        List<ArticleViewModel> GetArticles();
        ArticleViewModel? GetArticle(int id);
        void AddArticle(ArticleViewModel article);
        void RemoveArticle(int id);
        void UpdateArticle(ArticleViewModel article);
    }
}
