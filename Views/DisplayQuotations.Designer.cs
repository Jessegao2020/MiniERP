namespace MiniERP.Views
{
    partial class DisplayQuotations
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            newBtn = new Button();
            dupBtn = new Button();
            deleteBtn = new Button();
            toolTip1 = new ToolTip(components);
            quotationDataGrid = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            ((System.ComponentModel.ISupportInitialize)quotationDataGrid).BeginInit();
            SuspendLayout();
            // 
            // newBtn
            // 
            newBtn.Location = new Point(3, 3);
            newBtn.Name = "newBtn";
            newBtn.Size = new Size(55, 50);
            newBtn.TabIndex = 0;
            newBtn.Text = "New";
            newBtn.UseVisualStyleBackColor = true;
            newBtn.Click += newBtn_Click;
            // 
            // dupBtn
            // 
            dupBtn.Location = new Point(64, 3);
            dupBtn.Name = "dupBtn";
            dupBtn.Size = new Size(55, 50);
            dupBtn.TabIndex = 1;
            dupBtn.Text = "D";
            toolTip1.SetToolTip(dupBtn, "Duplicate");
            dupBtn.UseVisualStyleBackColor = true;
            dupBtn.Click += dupBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Location = new Point(125, 3);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(55, 50);
            deleteBtn.TabIndex = 2;
            deleteBtn.Text = "X";
            toolTip1.SetToolTip(deleteBtn, "Delete");
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // quotationDataGrid
            // 
            quotationDataGrid.AccessibleName = "Table";
            quotationDataGrid.AllowResizingColumns = true;
            quotationDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            quotationDataGrid.AutoGenerateColumns = false;
            quotationDataGrid.AutoSizeColumnsMode = Syncfusion.WinForms.DataGrid.Enums.AutoSizeColumnsMode.Fill;
            quotationDataGrid.FilterRowPosition = Syncfusion.WinForms.DataGrid.Enums.RowPosition.FixedTop;
            quotationDataGrid.Location = new Point(0, 59);
            quotationDataGrid.Name = "quotationDataGrid";
            quotationDataGrid.PreviewRowHeight = 42;
            quotationDataGrid.ShowGroupDropArea = true;
            quotationDataGrid.Size = new Size(1816, 970);
            quotationDataGrid.Style.BorderColor = Color.FromArgb(100, 100, 100);
            quotationDataGrid.Style.CheckBoxStyle.CheckedBackColor = Color.FromArgb(0, 120, 215);
            quotationDataGrid.Style.CheckBoxStyle.CheckedBorderColor = Color.FromArgb(0, 120, 215);
            quotationDataGrid.Style.CheckBoxStyle.IndeterminateBorderColor = Color.FromArgb(0, 120, 215);
            quotationDataGrid.Style.HyperlinkStyle.DefaultLinkColor = Color.FromArgb(0, 120, 215);
            quotationDataGrid.TabIndex = 3;
            quotationDataGrid.Text = "sfDataGrid1";
            quotationDataGrid.CellDoubleClick += quotationDataGrid_CellDoubleClick;
            // 
            // DisplayQuotations
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(quotationDataGrid);
            Controls.Add(deleteBtn);
            Controls.Add(dupBtn);
            Controls.Add(newBtn);
            Name = "DisplayQuotations";
            Size = new Size(1816, 1029);
            Load += DisplayQuotations_Load;
            ((System.ComponentModel.ISupportInitialize)quotationDataGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button newBtn;
        private Button dupBtn;
        private ToolTip toolTip1;
        private Button deleteBtn;
        private Syncfusion.WinForms.DataGrid.SfDataGrid quotationDataGrid;
    }
}
