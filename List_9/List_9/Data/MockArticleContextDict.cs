using List_9.Models.ViewModels;

namespace List_9.Data
{
    public class MockArticleContextDict : IArticleContext
    {
        Dictionary<int, ArticleViewModel> articles;

        public MockArticleContextDict()
        {
            articles = new Dictionary<int, ArticleViewModel>();
            articles.Add(0, new ArticleViewModel(0, "Macbook", (float)4500.51, new DateTime(2028, 11, 23), Category.Electronics));
            articles.Add(1, new ArticleViewModel(1, "Hammer", (float)24.99, new DateTime(2099, 10, 10), Category.Tools));
            articles.Add(2, new ArticleViewModel(2, "Chair", (float)349.99, DateTime.Now, Category.Furniture));
        }
        public List<ArticleViewModel> GetArticles()
        {
            return articles
                .Select(a => a.Value)
                .ToList();
        }
        public ArticleViewModel GetArticle(int id)
        {
            return articles[id];
        }
        public void AddArticle(ArticleViewModel article) 
        {
            int nextId = articles.Max(a => a.Key) + 1;
            article.Id = nextId;
            articles.Add(nextId, article);
        }
        public void RemoveArticle(int id) 
        {
            if(!articles.Remove(id))
                Console.WriteLine("No such element");
        }
        public void UpdateArticle(ArticleViewModel article)
        {
            articles[article.Id] = article;
        }
    }
}
