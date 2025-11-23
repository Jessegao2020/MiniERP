using MiniERP.Controllers;
using MiniERP.Models;
using MiniERP.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace MiniERP.Views
{
    public partial class QuotationDetails : UserControl
    {
        // 待处理的Id
        private string QuotationId { get; set; }
        private int? QuotationItemId { get; set; }
        private int articleId { get; set; }

        private UserConfig userConfig;
        private string configFilePath = Path.Combine(Application.StartupPath, "userConfig.json");

        private readonly QuotationDetailsController _controller;
        private readonly FileServices _service;

        // 定义事件
        public event EventHandler QuotationSaved;
        public event EventHandler PreviewBtnClicked;

        // 构造函数
        public QuotationDetails(string quotationId, QuotationDetailsController controller, FileServices fileService)
        {
            InitializeComponent();

            _controller = controller;
            _service = fileService;

            QuotationId = quotationId;
            quotationNoBox.Text = quotationId;

            userConfig = UserConfig.LoadConfig(configFilePath);

            // 设置默认值
            unitComboBox.SelectedIndex = 0;

            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "ItemNo",
                HeaderText = "No."
            });
            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Name",
                HeaderText = "Article"
            });
            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Quantity",
                HeaderText = "Quantity"
            });
            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Price",
                HeaderText = "Price"
            });
            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Unit",
                HeaderText = "Unit"
            });
            quotationItemGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Amount",
                HeaderText = "Amount"
            });
        }

        #region 控件事件

        private void articleNameBox_TextChanged(object sender, EventArgs e)
        {
            string keyword = articleNameBox.Text;
            var results = _controller.SearchMatchArticles(keyword);

            UpdateSuggestionListBox(results);
        }

        private void suggestionListBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (suggestionListBox.SelectedItem is KeyValuePair<int, string> selectedItem)
            {
                int selectedArticleId = selectedItem.Key;

                using (var context = new ERPDbContext())
                {
                    var selectedArticle = context.Articles
                        .AsNoTracking()
                        .FirstOrDefault(a => a.Id == selectedArticleId);

                    if (selectedArticle != null)
                    {
                        articleId = selectedArticle.Id;
                        articleNameBox.Text = selectedArticle.Name;
                        priceBox.Text = selectedArticle.Price.ToString();
                        amountBox.Text = (Decimal.Parse(priceBox.Text) * quantityUpDown.Value).ToString();
                        descriptionENTextbox.Text = selectedArticle.Description_EN;
                    }
                }

                suggestionListBox.Visible = false;
            }
        }

        private void quantityUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(priceBox.Text))
            {
                amountBox.Text = (Decimal.Parse(priceBox.Text) * quantityUpDown.Value).ToString();
            }
        }

        private void priceBox_TextChanged(object sender, EventArgs e)
        {
            // 尝试将价格文本解析为数字
            decimal price;
            if (decimal.TryParse(priceBox.Text, out price))
            {
                // 如果解析成功，计算金额
                amountBox.Text = (price * quantityUpDown.Value).ToString();
            }
            else
            {
                // 如果解析失败，清空金额框或设置为 0
                amountBox.Text = "0"; // 或者设置为空 amountBox.Clear();
            }
        }

        private void quotationItemGrid_CellDoubleClick(object sender, Syncfusion.WinForms.DataGrid.Events.CellClickEventArgs e)
        {
            if (quotationItemGrid.SelectedItem != null)
            {
                var selectedItem = quotationItemGrid.SelectedItem as QuotationItems;

                if (selectedItem != null)
                {
                    // 重新加载导航属性数据
                    using (var dbContext = new ERPDbContext())
                    {
                        selectedItem = dbContext.QuotationItems
                            .Include(q => q.Article)
                            .FirstOrDefault(q => q.Id == selectedItem.Id);
                    }

                    // 加载数据到 TextBox
                    LoadArticleToTextboxes(selectedItem);
                }
            }
        }

        private void QuotationDetails_Load(object sender, EventArgs e)
        {
            _controller.LoadQuotationItems(quotationNoBox.Text);
            quotationItemGrid.DataSource = _controller.QuotationItems;
        }

        #endregion

        #region 内部方法

        private QuotationItems GetItemsFromInputs()
        {

            // 提取 Name 和 Unit 允许为空，其它字段（如 Price 和 Amount）需要有值
            decimal price = 0;
            decimal amount = 0;

            // 如果价格为空或无效，则使用默认值（例如 0）
            if (!decimal.TryParse(priceBox.Text, out price))
            {
                price = 0; // 默认值
            }

            // 如果金额为空或无效，则使用默认值（例如 0）
            if (!decimal.TryParse(amountBox.Text, out amount))
            {
                amount = 0; // 默认值
            }

            // 如果字段为空，可以通过条件设置 null 或默认值
            string? name = string.IsNullOrWhiteSpace(articleNameBox.Text) ? null : articleNameBox.Text;
            string? description_EN = string.IsNullOrWhiteSpace(descriptionENTextbox.Text) ? null : descriptionENTextbox.Text;
            string? unit = string.IsNullOrWhiteSpace(unitComboBox.Text) ? null : unitComboBox.Text;
            string? quotationId = string.IsNullOrWhiteSpace(quotationNoBox.Text) ? null : quotationNoBox.Text;
            int itemNo = _controller.GetBiggestQuoationItemNo(QuotationId);

            // 返回 QuotationItems 实例
            return new QuotationItems
            {
                ItemNo = itemNo,
                Name = name,  // 如果为空会设置为 null
                Description_EN = description_EN,
                Price = price,  // 价格为默认值 0 或用户输入值
                Quantity = (int)quantityUpDown.Value,
                Unit = unit,  // 如果为空会设置为 null
                Amount = amount,  // 金额为默认值 0 或用户输入值
                QuotationId = quotationId,  // 如果为空会设置为 null
                ArticleId = articleId
            };
        }

        private Quotations GetQuotationDataFromTextboxes()
        {
            return new Quotations
            {
                QuotationId = quotationNoBox.Text,
                CustomerName = CompanyBox.Text,
                CustomerAddressStreet = streetBox.Text,
                CustomerAddressCity = cityBox.Text,
                CustomerAddressPostalCode = postalBox.Text,
                CustomerAddressCountry = countryBox.Text,
                CustomerContactPerson = contactBox.Text,
                CustomerContactTitle = titleBox.Text,

                Created = datePicker.Value.ToString(),
                QuotationCreator = userConfig.UserName,
                QuotationCreatorEmail = userConfig.UserEmail,
                QuotationCreatorPhone = userConfig.UserPhone,

                DeliveryTerm = deliveryTermBox.Text,
                DeliveryTime = deliveryDateBox.Text,
                PaymentTerm = paymentTermBox.Text,
                Validity = validityDatePicker.Value.ToString(),
                Note = noteBox.Text
            };
        }

        private void ClearItemInputs()
        {
            articleNameBox.Clear();
            priceBox.Clear();
            amountBox.Clear();
            quantityUpDown.Value = 1;
            amountBox.Clear();
            descriptionENTextbox.Clear();

            QuotationItemId = null;
        }

        private void LoadArticleToTextboxes(QuotationItems item)
        {
            articleNameBox.Text = item.Name;
            descriptionENTextbox.Text = item.Description_EN;
            priceBox.Text = item.Price.ToString();
            quantityUpDown.Value = item.Quantity;
            unitComboBox.Text = item.Unit;
            amountBox.Text = item.Amount.ToString();

            QuotationItemId = item.Id;
        }

        public void LoadQuotationToTextboxes(Quotations quotation)
        {
            quotationNoBox.Text = quotation.QuotationId.ToString();
            CompanyBox.Text = quotation.CustomerName;
            titleBox.SelectedItem = quotation.CustomerContactTitle;
            contactBox.Text = quotation.CustomerContactPerson;
            streetBox.Text = quotation.CustomerAddressStreet;
            cityBox.Text = quotation.CustomerAddressCity;
            countryBox.Text = quotation.CustomerAddressCountry;
            postalBox.Text = quotation.CustomerAddressPostalCode;
            deliveryTermBox.Text = quotation.DeliveryTerm;
            deliveryDateBox.Text = quotation.DeliveryTime;
            paymentTermBox.Text = quotation.PaymentTerm;
            noteBox.Text = quotation.Note;
            datePicker.Text = quotation.Created;
            validityDatePicker.Text = quotation.Validity;

            QuotationId = quotation.QuotationId;
        }

        private void UpdateSuggestionListBox(List<KeyValuePair<int, string>> articles)
        {
            suggestionListBox.Items.Clear();

            foreach (var article in articles)
            {
                suggestionListBox.Items.Add(article);
            }

            suggestionListBox.DisplayMember = "Value";
            suggestionListBox.ValueMember = "Key";

            // 控制 ListBox 的显示/隐藏逻辑
            if (suggestionListBox.Items.Count > 0 && articleNameBox.Focused)
            {
                suggestionListBox.Visible = true;
            }
            else
            {
                suggestionListBox.Visible = false;
            }


        }


        #endregion

        #region 按钮点击事件

        private void saveBtn_Click(object sender, EventArgs e)
        {
            var quotations = GetQuotationDataFromTextboxes();
            _controller.SaveQuotation(QuotationId, quotations);


            QuotationSaved?.Invoke(this, EventArgs.Empty);
        }

        private void articleSaveBtn_Click(object sender, EventArgs e)
        {
            var quotationItem = GetItemsFromInputs();
            _controller.SaveArticle(QuotationItemId, quotationItem);
            _controller.LoadQuotationItems(quotationNoBox.Text);
            ClearItemInputs();
        }

        private void articleDiscardBtn_Click(object sender, EventArgs e)
        {
            ClearItemInputs();
        }

        private void articleDeleteBtn_Click(object sender, EventArgs e)
        {
            var selectedRow = quotationItemGrid.SelectedItem;

            if (selectedRow != null)
            {
                int idToDelete = Convert.ToInt32(quotationItemGrid.View.GetPropertyAccessProvider().GetValue(selectedRow, "Id"));
                var confirmResult = MessageBox.Show("Delete this article?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (confirmResult == DialogResult.Yes)
                {
                    // Delegate deletion logic to the controller
                    _controller.DeleteArticle(idToDelete);

                    // Refresh data
                    _controller.LoadQuotationItems(QuotationId);
                }
            }
            else
            {
                MessageBox.Show("Please select an article to delete.");
            }
        }

        #endregion                      

        //  Article ID 存入本地 ArticleId 变量
        public void DisplayQuotationsController_NewQuotationCreated(object sender, string newQuotationId)
        {
            QuotationId = newQuotationId;
        }

        private void exportBtn_Click(object sender, EventArgs e)
        {
            Quotations quotation = _controller.GetCurrentQuotationData(QuotationId);
            var customer = GetLocalTextboxInput();
            FileServices.GenerateQuotationPDF(quotation, customer);
            List<QuotationItems> items = quotation.QuotationItems;
        }

        private Customers GetLocalTextboxInput()
        {
            var customer = new Customers
            {
                CompanyName = CompanyBox.Text,
                Conatct = contactBox.Text,
                ContactTitle = titleBox.Text,
                Street = streetBox.Text,
                PostalCode = postalBox.Text,
                City = cityBox.Text,
                Country = countryBox.Text
            };

            return customer;
        }

        private void articleSaveBtn_Click_1(object sender, EventArgs e)
        {

        }

        private void articleDiscardBtn_Click_1(object sender, EventArgs e)
        {

        }

        private void articleDeleteBtn_Click_1(object sender, EventArgs e)
        {

        }

        private void quantityUpDown_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void priceBox_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void saveBtn_Click_1(object sender, EventArgs e)
        {

        }

        private void exportBtn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
