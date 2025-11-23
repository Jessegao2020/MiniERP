using Microsoft.Extensions.Configuration;
using MiniERP.Models;
using MiniERP.Services;
using System.ComponentModel;

namespace MiniERP.Controllers
{
    public class DisplayQuotationsController
    {
        public event EventHandler<string> NewQuotationCreated;
        public BindingList<Quotations> Quotations { get; private set; }

        public DisplayQuotationsController()
        {
            Quotations = new BindingList<Quotations>();
        }
        public void LoadQuoations()
        {
            using (var context = new ERPDbContext())
            {
                var quotations = context.Quotations.ToList();
                Quotations.Clear();

                foreach (var quotation in quotations)
                {
                    Quotations.Add(quotation);
                }
            }
        }

        //新增空白Quotation，并将新增条目的ID广播给订阅者
        public string CreateNewQuotation()
        {
            using (var context = new ERPDbContext())
            {
                Quotations newQuotation = new Quotations();

                // 自动生成 QuotationId
                newQuotation.QuotationId = AutoGenerateQuotationId(context);
                context.Quotations.Add(newQuotation);
                context.SaveChanges();

                NewQuotationCreated?.Invoke(this, newQuotation.QuotationId); // 广播 Quotation ID
                return newQuotation.QuotationId;
            }
        }

        private string AutoGenerateQuotationId(ERPDbContext context)
        {
            // 固定部分
            const string fixedText = "INTPAN";

            // 获取当前年份、用户编码和日期
            string year = DateTime.Now.Year.ToString();
            string personCode = UserConfig.LoadConfig(Path.Combine(Application.StartupPath, "userConfig.json")).UserCode;
            string date = DateTime.Now.ToString("MMdd");

            // 获取当天的计数器值
            int incrementedNum = GetTodayIncrementedNum(context, year + fixedText + personCode + date);

            // 格式化计数器为两位数字
            string formattedCounter = incrementedNum.ToString("D2");

            // 生成完整的 QuotationId
            return year + fixedText + personCode + date + formattedCounter;
        }

        private int GetTodayIncrementedNum(ERPDbContext context, string baseId)
        {
            // 查询 Quotations 表中当天生成的 QuotationId
            var todayQuotations = context.Quotations
                .Where(q => q.QuotationId.StartsWith(baseId))
                .Select(q => q.QuotationId)
                .ToList();

            // 提取计数器部分并找出最大值
            int maxCounter = todayQuotations
                .Select(q => int.TryParse(q.Substring(baseId.Length), out int counter) ? counter : 0)
                .DefaultIfEmpty(0)
                .Max();

            return maxCounter + 1;   // 返回递增后的计数器值
        }

        public bool DeleteQuotation(string idToDelete)
        {
            using (var context = new ERPDbContext())
            {
                var quotationToDelete = context.Quotations.SingleOrDefault(a => a.QuotationId == idToDelete);

                if (quotationToDelete != null)
                {
                    context.Quotations.Remove(quotationToDelete);
                    context.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        public void DuplicateQuotation(Quotations selectedQuotation)
        {
            if (selectedQuotation == null) return;

            var newQuotation = new Quotations
            {
                CustomerName = selectedQuotation.CustomerName,
                CustomerAddressCity = selectedQuotation.CustomerAddressCity,
                CustomerAddressCountry = selectedQuotation.CustomerAddressCountry,
                CustomerAddressPostalCode = selectedQuotation.CustomerAddressPostalCode,
                CustomerAddressStreet = selectedQuotation.CustomerAddressStreet,
                CustomerContactPerson = selectedQuotation.CustomerContactPerson,
                CustomerContactTitle = selectedQuotation.CustomerContactTitle,
                DeliveryTerm = selectedQuotation.DeliveryTerm,
                DeliveryTime = selectedQuotation.DeliveryTime,
                PaymentTerm = selectedQuotation.PaymentTerm,
                Note = selectedQuotation.Note,
            };

            using (var context = new ERPDbContext())
            {
                newQuotation.QuotationId = AutoGenerateQuotationId(context);
                context.Quotations.Add(newQuotation);
                context.SaveChanges();
            }
        }
    }
}
