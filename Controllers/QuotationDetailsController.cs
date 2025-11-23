using MiniERP.Models;
using MiniERP.Services;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace MiniERP.Controllers
{
    public class QuotationDetailsController
    {        
        public BindingList<QuotationItems> QuotationItems { get; private set; }

        public QuotationDetailsController()
        {
            QuotationItems = new BindingList<QuotationItems>();
        }

        public void SaveQuotation(string Id, Quotations quotation)
        {
            using (var context = new ERPDbContext())
            {
                if (!string.IsNullOrEmpty(Id))
                {
                    // 编辑模式：更新已有记录
                    var existingQuotation = context.Quotations.SingleOrDefault(a => a.QuotationId == Id);
                    if (existingQuotation != null)
                    {
                        UpdateQuotation(existingQuotation, quotation);
                    }
                }
                else
                {
                    // 新增模式：添加新记录
                    context.Quotations.Add(quotation);
                }
                context.SaveChanges();
            }
        }

        private void UpdateQuotation(Quotations existingQuotation, Quotations newQuotation)
        {
            existingQuotation.CustomerAddressCity = newQuotation.CustomerAddressCity;
            existingQuotation.CustomerAddressStreet = newQuotation.CustomerAddressStreet;
            existingQuotation.CustomerAddressPostalCode = newQuotation.CustomerAddressPostalCode;
            existingQuotation.CustomerAddressCountry = newQuotation.CustomerAddressCountry;
            existingQuotation.Validity = newQuotation.Validity;
            existingQuotation.DeliveryTerm = newQuotation.DeliveryTerm;
            existingQuotation.DeliveryTime = newQuotation.DeliveryTime;
            existingQuotation.CustomerContactTitle = newQuotation.CustomerContactTitle;
            existingQuotation.CustomerContactPerson = newQuotation.CustomerContactPerson;
            existingQuotation.CustomerName = newQuotation.CustomerName;
            existingQuotation.PaymentTerm = newQuotation.PaymentTerm;
            existingQuotation.Note = newQuotation.Note;
        }

        public void SaveArticle(int? itemId, QuotationItems item)
        {
            using (var context = new ERPDbContext())
            {
                if (itemId.HasValue)
                {
                    // 编辑模式：更新已有记录
                    var existingItem = context.QuotationItems.SingleOrDefault(a => a.Id == itemId.Value);
                    if (existingItem != null)
                    {
                        UpdateArticle(existingItem, item);
                    }
                }
                else
                {
                    // 新增模式：添加新记录
                    context.QuotationItems.Add(item);
                }

                context.SaveChanges();
            }
        }

        public void DeleteArticle(int idToDelete)
        {
            using (var context = new ERPDbContext())
            {
                var itemToDelete = context.QuotationItems.SingleOrDefault(a => a.Id == idToDelete);

                if (itemToDelete != null)
                {
                    context.QuotationItems.Remove(itemToDelete);
                    context.SaveChanges();
                }
            }
        }

        public void LoadQuotationItems(string quotationId)
        {
            using (var context = new ERPDbContext())
            {
                var quotationItems = context.QuotationItems
                    .Where(items => items.QuotationId == quotationId)
                    .ToList();

                QuotationItems.Clear();

                foreach (var item in quotationItems)
                {
                    QuotationItems.Add(item);
                }
                Debug.WriteLine(QuotationItems.Count.ToString());                
            }
        }

        public List<KeyValuePair<int, string>> SearchMatchArticles(string keyword)
        {
            using (var context = new ERPDbContext())
            {
                keyword = keyword.ToLower();
                // 在数据库中先查询匿名类型的数据
                var result = context.Articles
                    .Where(a => a.Name.ToLower().Contains(keyword))
                    .Take(10)   // 限制显示条数
                    .AsNoTracking()
                    .Select(a => new { a.Id, a.Name }) // 使用匿名对象
                    .ToList(); // 执行查询并加载到内存

                // 在内存中将匿名对象转换为 KeyValuePair
                return result
                    .Select(a => new KeyValuePair<int, string>(a.Id, a.Name))
                    .ToList();
            }
        }

        public void ArticleMoveUp(string quotationId, int currentPosition)
        {

        }

        public void ArticleMoveDown() { }

        private void UpdateArticle(QuotationItems existingItem, QuotationItems newItem)
        {
            existingItem.Name = newItem.Name;
            existingItem.Price = newItem.Price;
            existingItem.Unit = newItem.Unit;
            existingItem.Quantity = newItem.Quantity;
            existingItem.Amount = newItem.Amount;
            existingItem.Description_EN = newItem.Description_EN;
        }

        public Quotations GetCurrentQuotationData(string quotationId)
        {
            using (var context = new ERPDbContext())
            {
                var result = context.Quotations
                    .Include("QuotationItems")          // 加载 QuotationItems
                    .Include("QuotationItems.Article")  // 加载 Article
                    .FirstOrDefault(a => a.QuotationId == quotationId);
                return result;
            }
        }

        public int GetBiggestQuoationItemNo(string quotationId)
        {
            using (var context = new ERPDbContext())
            {
                // 获取当前报价单下的所有报价单项目
                var quotationItems = context.QuotationItems
                    .Where(qi => qi.QuotationId == quotationId)
                    .OrderBy(qi => qi.ItemNo)  // 排序，确保ItemNo递增
                    .ToList();

                // 获取最大ItemNo，如果没有项目，默认设置为0
                int newItemNo = (quotationItems.Count > 0) ? quotationItems.Max(qi => qi.ItemNo) + 1 : 1;
                return newItemNo;
            }
        }
    }
}
