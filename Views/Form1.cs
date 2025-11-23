using MiniERP.Controllers;
using MiniERP.Models;
using MiniERP.Services;
using MiniERP.Views;
using System.Diagnostics;

namespace MiniERP
{
    public partial class Form1 : Form
    {
        DisplayArticles da;
        DisplayQuotations dq;

        private DisplayArticlesController displayArticlesController;
        private DisplayQuotationsController displayQuotationsController;
        private QuotationDetailsController quotationDetailsController;

        // 构造函数
        public Form1()
        {
            InitializeComponent();

            displayArticlesController = new DisplayArticlesController();
            displayQuotationsController = new DisplayQuotationsController();
            quotationDetailsController = new QuotationDetailsController();

            da = new DisplayArticles(displayArticlesController);
            dq = new DisplayQuotations(displayQuotationsController);

            // 事件订阅
            da.NewBtnClicked += DisplayArticles_NewBtnCLicked;
            da.ArticleRowDoubleClicked += DisplayArticles_ArticleRowDoubleClicked;
            dq.QuotationNewBtnClicked += DisplayQuotations_QuotationNewBtnClicked;
            dq.QuotationRowDoubleClicked += DisplayQuotations_QuotationRowDoubleClicked;
        }

        // 创建新标签页
        private void CreateNewTab(string tabName, Func<UserControl> createUserControl)
        {
            // 检查是否已经存在同名 Tab
            foreach (TabPage tabPage in contentTabControl.TabPages)
            {
                if (tabPage.Name == tabName)
                {
                    contentTabControl.SelectedTab = tabPage; // 激活已存在的 Tab
                    return;
                }
            }

            // 如果没有找到现有的 Tab，创建一个新的 UserControl 实例
            UserControl userControl = createUserControl();

            TabPage newTab = new TabPage(tabName) { Name = tabName };
            userControl.Dock = DockStyle.Fill;
            newTab.Controls.Add(userControl);

            contentTabControl.Controls.Add(newTab);
            contentTabControl.SelectedTab = newTab;

            if (userControl is ArticleDetails ad)
            {
                ad.ArticleSaved += ArticleDetails_ArticleSaved;
            }

            if (userControl is QuotationDetails qd)
            {
                qd.QuotationSaved += QuotationDetails_QuotationSaved;
            }
        }

        #region 按钮点击事件
        private void articleBtn_Click(object sender, EventArgs e)
        {
            CreateNewTab("Article", () => da);
        }

        private void quoteBtn_Click(object sender, EventArgs e)
        {
            CreateNewTab("Quotations", () => dq);
        }

        private void userBtn_Click(object sender, EventArgs e)
        {
            CreateNewTab("User Settings", () => new UserSettings());
        }
        #endregion

        #region 订阅的事件的处理方法           
        private void DisplayArticles_NewBtnCLicked(object sender, EventArgs e)
        {
            var ad = new ArticleDetails(new ArticleDetailsController());
            displayArticlesController.NewArticleCreated += ad.DisplayArticlesController_NewArticleCreated;
            CreateNewTab("New Article", () => ad);
        }

        private void DisplayArticles_ArticleRowDoubleClicked(object sender, Articles selectedArticle)
        {
            // 检查是否已存在名为 "Article Details" 的 Tab
            foreach (TabPage tabPage in contentTabControl.TabPages)
            {
                if (tabPage.Name == "Article Details")
                {
                    // 如果已存在，则激活该 Tab 并调用 LoadArticleToTextboxes
                    var ad = tabPage.Controls.OfType<ArticleDetails>().FirstOrDefault();
                    if (ad != null)
                    {
                        ad.LoadArticleToTextboxes(selectedArticle); // 加载数据                       
                    }
                    contentTabControl.SelectedTab = tabPage;
                    return; // 结束方法，避免创建新 Tab
                }
            }

            CreateNewTab("Article Details", () => {
                var ad = new ArticleDetails(new ArticleDetailsController());
                ad.LoadArticleToTextboxes(selectedArticle);
                return ad;
            });
        }

        private void ArticleDetails_ArticleSaved(object sender, EventArgs e)
        {
            displayArticlesController.LoadArticles();

            // 关闭当前的 TabPage 或 UserControl
            if (sender is ArticleDetails articleDetails)
            {
                // 移除 TabPage 或关闭 UserControl
                var parentTabPage = articleDetails.Parent as TabPage;
                if (parentTabPage != null)
                {
                    contentTabControl.TabPages.Remove(parentTabPage);
                }
            }
        }

        private void DisplayQuotations_QuotationNewBtnClicked(object sender, string quotationId)
        {
            var qd = new QuotationDetails(quotationId, new QuotationDetailsController(), new FileServices());
            displayQuotationsController.NewQuotationCreated += qd.DisplayQuotationsController_NewQuotationCreated;
            CreateNewTab("New Quotation", () => qd);
        }

        private void DisplayQuotations_QuotationRowDoubleClicked(object sender, Quotations selectedQuotation)
        {
            // 检查是否已存在名为 "Quotation Details" 的 Tab
            foreach (TabPage tabPage in contentTabControl.TabPages)
            {
                if (tabPage.Name == "Quotation Details")
                {
                    // 如果已存在，则激活该 Tab 并调用 LoadData
                    var qd = tabPage.Controls.OfType<QuotationDetails>().FirstOrDefault();
                    if (qd != null)
                    {
                        qd.LoadQuotationToTextboxes(selectedQuotation); // 加载数据
                        quotationDetailsController.LoadQuotationItems(selectedQuotation.QuotationId);
                    }
                    contentTabControl.SelectedTab = tabPage;
                    return; // 结束方法，避免创建新 Tab
                }
            }

            CreateNewTab("Quotation Details", () => {

                var qd = new QuotationDetails(selectedQuotation.QuotationId, quotationDetailsController, new FileServices());
                qd.LoadQuotationToTextboxes(selectedQuotation);
                quotationDetailsController.LoadQuotationItems(selectedQuotation.QuotationId);
                return qd;
            });
        }

        private void QuotationDetails_QuotationSaved(object sender, EventArgs e)
        {
            displayQuotationsController.LoadQuoations();

            //// 关闭当前的 TabPage 或 UserControl
            //if (sender is QuotationDetails quotationDetails)
            //{
            //    // 移除 TabPage 或关闭 UserControl
            //    var parentTabPage = quotationDetails.Parent as TabPage;
            //    if (parentTabPage != null)
            //    {
            //        contentTabControl.TabPages.Remove(parentTabPage);
            //    }
            //}
        }
        #endregion
    }
}
