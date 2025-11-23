using MiniERP.Controllers;
using MiniERP.Models;
using Syncfusion.WinForms.DataGrid.Events;
using Syncfusion.WinForms.DataGrid.Enums;

namespace MiniERP.Views
{
    public partial class DisplayQuotations : UserControl
    {
        Color oddRow = Color.Transparent;
        Color evenRow = Color.AliceBlue;
        private readonly DisplayQuotationsController _controller;

        // 定义事件
        public event EventHandler<string>? QuotationNewBtnClicked;
        public event EventHandler<Quotations>? QuotationRowDoubleClicked;

        // 构造函数
        public DisplayQuotations(DisplayQuotationsController controller)
        {
            InitializeComponent();
            _controller = controller;
            quotationDataGrid.QueryRowStyle += QuotationDataGrid_QueryRowStyle;

            // 定义表格标题
            var columns = new[]
            {
                new { MappingName = "QuotationId", HeaderText = "Quotation" },
                new { MappingName = "CustomerName", HeaderText = "Company" },
                new { MappingName = "CustomerAddressStreet", HeaderText = "Street" },
                new { MappingName = "CustomerAddressCity", HeaderText = "City" },
                new { MappingName = "CustomerAddressPostalCode", HeaderText = "Postal Code" },
                new { MappingName = "CustomerAddressCountry", HeaderText = "Country" },
                new { MappingName = "CustomerContactTitle", HeaderText = "Title" },
                new { MappingName = "CustomerContactPerson", HeaderText = "Contact" },
                new { MappingName = "QuotationCreator", HeaderText = "Creator" },
                new { MappingName = "DeliveryTerm", HeaderText = "Delivery Term" },
                new { MappingName = "DeliveryTime", HeaderText = "Delivery Time" },
                new { MappingName = "PaymentTerm", HeaderText = "Payment Term" },
            };
            foreach (var column in columns)
            {
                quotationDataGrid.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
                {
                    MappingName = column.MappingName,
                    HeaderText = column.HeaderText
                });
            }
        }        

        private void DisplayQuotations_Load(object sender, EventArgs e)
        {
            _controller.LoadQuoations();
            quotationDataGrid.DataSource = _controller.Quotations;
        }

        // 定义 Row 的颜色
        private void QuotationDataGrid_QueryRowStyle(object sender, QueryRowStyleEventArgs e)
        {
            if (e.RowType == RowType.DefaultRow && e.RowIndex % 2 == 0)
                e.Style.BackColor = evenRow;
            else
                e.Style.BackColor = oddRow;
        }

        private void quotationDataGrid_CellDoubleClick(object sender, CellClickEventArgs e)
        {
            if (quotationDataGrid.SelectedItem != null)
            {
                var selectedQuotation = quotationDataGrid.SelectedItem as Quotations;
                if (selectedQuotation != null)
                {
                    QuotationRowDoubleClicked?.Invoke(this, selectedQuotation);
                }
            }
        }


        #region 按钮点击事件

        private void newBtn_Click(object sender, EventArgs e)
        {

            var quotationId = _controller.CreateNewQuotation();
            _controller.LoadQuoations();
            QuotationNewBtnClicked?.Invoke(this, quotationId);
        }

        private void dupBtn_Click(object sender, EventArgs e)
        {
            var selectedQuotation = quotationDataGrid.SelectedItem as Quotations;

            if (selectedQuotation != null)
            {
                var confirmResult = MessageBox.Show("Duplicate this quotation?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (confirmResult == DialogResult.Yes)
                {
                    _controller.DuplicateQuotation(selectedQuotation);
                    _controller.LoadQuoations();
                }
            }
            else
            {
                MessageBox.Show("Please select a quotation to delete.");
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            var selectedRow = quotationDataGrid.SelectedItem;

            if (selectedRow != null)
            {
                string? idToDelete = Convert.ToString(quotationDataGrid.View.GetPropertyAccessProvider().GetValue(selectedRow, "QuotationId"));
                var confirmResult = MessageBox.Show("Are you sure you want to delete this quotation?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (confirmResult == DialogResult.Yes)
                {
                    _controller.DeleteQuotation(idToDelete);
                    _controller.LoadQuoations();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        #endregion

        
    }
}
