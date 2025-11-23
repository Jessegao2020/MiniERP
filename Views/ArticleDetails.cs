using MiniERP.Controllers;
using MiniERP.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniERP.Views
{
    public partial class ArticleDetails : UserControl
    {
        // 声明待处理Article的Id
        private int? ArticleId { get; set; }

        // 定义事件
        public event EventHandler ArticleSaved;

        // 实例化相应的controller
        private readonly ArticleDetailsController _controller;

        // 构造函数
        public ArticleDetails(ArticleDetailsController controller)
        {
            InitializeComponent();
            _controller = controller;
        }

        // 将监听到的 Article ID 存入本地 ArticleId 变量
        public void DisplayArticlesController_NewArticleCreated(object sender, int newArticleId)
        {
            ArticleId = newArticleId;
        }

        // 将Textbox输入的内容保存为Article类
        private Articles GetArticleDataFromInput()
        {
            return new Articles
            {
                Name = articleNameBox.Text,
                Name_EN = articleNameENBox.Text,
                Category = productCategoryCb.Text,
                Price = decimal.TryParse(priceBox.Text, out var price) ? price : 0,
                MinimumPrice = decimal.TryParse(minPriceBox.Text, out var minPrice) ? minPrice : 0,
                Description = descriptionBox.Text,
                Description_EN = descriptionENBox.Text,
                Specification = specificationBox.Text,
                Discount = discountBox.Text,
                Note = noteBox.Text
            };
        }

        // 将指定Article数据加载到对应的Textbox
        public void LoadArticleToTextboxes(Articles article)
        {
            articleNameBox.Text = article.Name;
            articleNameENBox.Text = article.Name_EN;
            priceBox.Text = article.Price.ToString();
            minPriceBox.Text = article.MinimumPrice.ToString();
            usdPriceBox.Text = (Math.Ceiling(article.Price / 7)).ToString();
            discountBox.Text = article.Discount;
            specificationBox.Text = article.Specification;
            descriptionBox.Text = article.Description;
            descriptionENBox.Text = article.Description_EN;
            noteBox.Text = article.Note;

            ArticleId = article.Id;
        }

        // 转换人民币价格为美元价格
        private void priceBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                usdPriceBox.Text = _controller.ConvertCNYtoUSD(priceBox.Text).ToString();
            }
            catch
            {
                MessageBox.Show("Only numbers allowed.");
            }
        }

        //按钮点击事件
        //
        private void saveBtn_Click(object sender, EventArgs e)
        {
            var article = GetArticleDataFromInput();
            _controller.SaveArticle(ArticleId, article);

            ArticleSaved?.Invoke(this, EventArgs.Empty);
        }
    }
}
