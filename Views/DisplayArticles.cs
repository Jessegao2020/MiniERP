using MiniERP.Controllers;
using MiniERP.Models;
using Syncfusion.WinForms.DataGrid.Events;
using Syncfusion.WinForms.DataGrid.Enums;
using Syncfusion.WinForms.DataGrid.Interactivity;

namespace MiniERP.Views
{
    public partial class DisplayArticles : UserControl
    {
        Color oddRow = Color.Transparent;
        Color evenRow = Color.AliceBlue;
        ColumnChooserPopup columnChooserPopup;

        // 定义事件
        public event EventHandler NewBtnClicked;
        public event EventHandler<Articles> ArticleRowDoubleClicked;

        // 实例化Controller
        private readonly DisplayArticlesController _controller;

        // 构造函数
        public DisplayArticles(DisplayArticlesController controller)
        {
            InitializeComponent();
            _controller = controller;
            sfDataGrid1.QueryRowStyle += SfDatagrid_QueryRowStyle;
            columnChooserPopup = new ColumnChooserPopup(sfDataGrid1);

            // 添加需要的列并绑定字段
            sfDataGrid1.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Name", // 绑定字段名
                HeaderText = "Article" // 显示标题
            });

            sfDataGrid1.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Price",
                HeaderText = "Price"
            });

            sfDataGrid1.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Discount",
                HeaderText = "Discount"
            });

            sfDataGrid1.Columns.Add(new Syncfusion.WinForms.DataGrid.GridTextColumn
            {
                MappingName = "Note",
                HeaderText = "Note"
            });
        }

        // 表格初始化方法
        private void DisplayArticles_Load(object sender, EventArgs e)
        {
            _controller.LoadArticles();
            sfDataGrid1.DataSource = _controller.Articles;
        }

        // 表格点击事件
        private void sfDataGrid1_CellDoubleClick(object sender, CellClickEventArgs e)
        {
            if (sfDataGrid1.SelectedItem != null)
            {
                var selectedArticle = sfDataGrid1.SelectedItem as Articles;
                if (selectedArticle != null)
                {
                    ArticleRowDoubleClicked?.Invoke(this, selectedArticle);
                }
            }
        }

        private void SfDatagrid_QueryRowStyle(object sender, QueryRowStyleEventArgs e)
        {
            if (e.RowType == RowType.DefaultRow && e.RowIndex % 2 == 0)
                e.Style.BackColor = evenRow;
            else
                e.Style.BackColor = oddRow;
        }

        #region 按钮点击事件
        private void newBtn_Click(object sender, EventArgs e)
        {
            NewBtnClicked?.Invoke(this, EventArgs.Empty);
            _controller.CreateNewArticle();
            _controller.LoadArticles();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            var selectedRow = sfDataGrid1.SelectedItem;

            if (selectedRow != null)
            {
                int idToDelete = Convert.ToInt32(sfDataGrid1.View.GetPropertyAccessProvider().GetValue(selectedRow, "Id"));
                var confirmResult = MessageBox.Show("Are you sure you want to delete this article?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (confirmResult == DialogResult.Yes)
                {
                    // Delegate deletion logic to the controller
                    bool isDeleted = _controller.DeleteArticle(idToDelete);
                    MessageBox.Show(isDeleted ? "Article deleted successfully." : "Failed to delete article.");

                    // Refresh data
                    _controller.LoadArticles();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        private void dupBtn_Click(object sender, EventArgs e)
        {
            var selectedArticle = sfDataGrid1.SelectedItem as Articles;

            _controller.DuplicateArticle(selectedArticle);
            _controller.LoadArticles();
        }
        #endregion


        private void showColumnChooserBtn_Click(object sender, EventArgs e)
        {
            columnChooserPopup.Show();
        }
    }
}
