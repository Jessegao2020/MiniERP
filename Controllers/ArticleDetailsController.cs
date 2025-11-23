using Microsoft.Extensions.Configuration;
using MiniERP.Models;
using MiniERP.Services;

namespace MiniERP.Controllers
{
    public class ArticleDetailsController
    {        
        public void SaveArticle(int? articleId, Articles articleData)
        {
            using (var context = new ERPDbContext())
            {
                if (articleId.HasValue)
                {
                    // 编辑模式：更新已有记录
                    var existingArticle = context.Articles.SingleOrDefault(a => a.Id == articleId.Value);
                    if (existingArticle != null)
                    {
                        UpdateArticle(existingArticle, articleData);
                    }
                }
                else
                {
                    // 新增模式：添加新记录
                    context.Articles.Add(articleData);
                }

                context.SaveChanges();
            }

        }

        private void UpdateArticle(Articles existingArticle, Articles newArticleData)
        {
            existingArticle.Name = newArticleData.Name;
            existingArticle.Name_EN = newArticleData.Name_EN;
            existingArticle.Category = newArticleData.Category;
            existingArticle.Price = newArticleData.Price;
            existingArticle.MinimumPrice = newArticleData.MinimumPrice;
            existingArticle.Description = newArticleData.Description;
            existingArticle.Description_EN = newArticleData.Description_EN;
            existingArticle.Specification = newArticleData.Specification;
            existingArticle.Discount = newArticleData.Discount;
            existingArticle.Note = newArticleData.Note;
        }

        public decimal ConvertCNYtoUSD(string cnyPrice)
        {
            decimal result = Math.Ceiling(Decimal.Parse(cnyPrice) / 7);
            return result;
        }
    }
}
