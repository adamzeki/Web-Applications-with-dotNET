using System.Diagnostics;
using List_9.Models.ViewModels;

namespace List_9.Data
{
    public class MockArticleContextList : IArticleContext
    {
        List<ArticleViewModel> articles = new List<ArticleViewModel>() {
            new ArticleViewModel(0, "Macbook", (float)4500.51, new DateTime(2028, 11, 23), Category.Electronics),
            new ArticleViewModel(1, "Hammer", (float)24.99, new DateTime(2099, 10, 10), Category.Tools),
            new ArticleViewModel(2, "Chair", (float)349.99, DateTime.Now, Category.Furniture)
        };
        public List<ArticleViewModel> GetArticles() { return articles; }
        public ArticleViewModel GetArticle(int id)
        {
            return articles.FirstOrDefault(art => (art.Id == id));
        }
        public void AddArticle(ArticleViewModel article)
        {
            int nextId = articles.Max(art => art.Id) + 1;
            article.Id = nextId;
            articles.Add(article);
        }
        public void RemoveArticle(int id)
        {
            ArticleViewModel? artToRemove = articles.FirstOrDefault(art => (art.Id == id));
            if (artToRemove != null)
                articles.Remove(artToRemove);
        }

        public void UpdateArticle(ArticleViewModel article)
        {
            articles = articles
                .Select(a => (a.Id == article.Id) ? article : a)
                .ToList();
        }
    }
}
