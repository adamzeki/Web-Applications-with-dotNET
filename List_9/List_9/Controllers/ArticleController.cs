using List_9.Data;
using List_9.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace List_9.Controllers
{
    public class ArticleController : Controller
    {
        private IArticleContext _articleContext;
        public ArticleController(IArticleContext articleContext)
        {
            _articleContext = articleContext;
        }
        // GET: ArticleController
        public ActionResult Index()
        {
            return View(_articleContext.GetArticles());
        }

        // GET: ArticleController/Details/5
        public ActionResult Details(int id)
        {
            return View(_articleContext.GetArticle(id));
        }

        // GET: ArticleController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ArticleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ArticleViewModel article)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _articleContext.AddArticle(article);
                    return RedirectToAction(nameof(Index));
                }
                return View(article);
            }
            catch
            {
                return View();
            }
        }

        // GET: ArticleController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_articleContext.GetArticle(id));
        }

        // POST: ArticleController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ArticleViewModel article)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    article.Id = id;
                    _articleContext.UpdateArticle(article);
                    return RedirectToAction(nameof(Index));
                }
                return View(article);
            }
            catch
            {
                return View();
            }
        }

        // GET: ArticleController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(_articleContext.GetArticle(id));
        }

        // POST: ArticleController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, ArticleViewModel article)
        {
            try
            {
                //dlaczego tu nie moze byc ModelState.IsValid?
                _articleContext.RemoveArticle(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
