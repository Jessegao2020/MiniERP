using Microsoft.Extensions.Configuration;
using MiniERP.Models;
using MiniERP.Services;
using System.ComponentModel;
using System.Diagnostics;

namespace MiniERP.Controllers
{    
    public class DisplayArticlesController
    {       
        // 定义事件
        public event EventHandler<int> NewArticleCreated;

        public BindingList<Articles> Articles { get; private set; }

        public DisplayArticlesController()
        {
            Articles = new BindingList<Articles>();
            Debug.WriteLine("controller loaded");
        }

        // 获取数据库中Articles条目添加到BindingList
        public void LoadArticles()
        {
            using (var context = new ERPDbContext())
            {
                var articles = context.Articles.ToList();
                Articles.Clear();

                foreach (var article in articles)
                {
                    Articles.Add(article);
                }
            }            
        }

        //新增空白Article，并将新增条目的ID广播给订阅者
        public void CreateNewArticle()
        {
            using (var context = new ERPDbContext())
            {
                Articles newArticle = new Articles();
                context.Articles.Add(newArticle);
                context.SaveChanges();

                int articleId = newArticle.Id;  // 提取新生成条目的ID
                NewArticleCreated?.Invoke(this, articleId); // 广播 Article ID
            }
        }

        // 删除Article
        public bool DeleteArticle(int idToDelete)
        {
            using (var context = new ERPDbContext())
            {
                var articleToDelete = context.Articles.SingleOrDefault(a => a.Id == idToDelete);

                if (articleToDelete != null)
                {
                    context.Articles.Remove(articleToDelete);
                    context.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        // 复制Article
        public void DuplicateArticle(Articles selectedArticle)
        {
            if (selectedArticle == null) return;

            var newArticle = new Articles
            {
                Name = selectedArticle.Name,
                Name_EN = selectedArticle.Name_EN,
                Category = selectedArticle.Category,
                Price = selectedArticle.Price,
                MinimumPrice = selectedArticle.MinimumPrice,
                Discount = selectedArticle.Discount,
                Specification = selectedArticle.Specification,
                Description = selectedArticle.Description,
                Description_EN = selectedArticle.Description_EN,
                Note = selectedArticle.Note
            };

            using (var context = new ERPDbContext())
            {
                context.Articles.Add(newArticle);
                context.SaveChanges();
            }
        }
    }
}
