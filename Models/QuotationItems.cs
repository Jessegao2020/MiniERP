using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniERP.Models
{
    public class QuotationItems
    {
        public int Id { get; set; }
        public string? QuotationId { get; set; }
        public int ItemNo { get; set; }
        public string? Name { get; set; }
        public string? Description_EN { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? Unit { get; set; }
        public decimal Amount { get; set; }

        // 外键字段 ArticleId
        public int? ArticleId { get; set; }

        // 导航属性到 Articles
        public virtual Articles? Article { get; set; }

        public virtual Quotations? Quotation { get; set; }
    }
}
