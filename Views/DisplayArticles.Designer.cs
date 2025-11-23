namespace MiniERP.Views
{
    partial class DisplayArticles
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
            sfDataGrid1 = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            toolTip1 = new ToolTip(components);
            showColumnChooserBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)sfDataGrid1).BeginInit();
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
            // sfDataGrid1
            // 
            sfDataGrid1.AccessibleName = "Table";
            sfDataGrid1.AllowEditing = false;
            sfDataGrid1.AllowResizingColumns = true;
            sfDataGrid1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sfDataGrid1.AutoGenerateColumns = false;
            sfDataGrid1.AutoSizeColumnsMode = Syncfusion.WinForms.DataGrid.Enums.AutoSizeColumnsMode.Fill;
            sfDataGrid1.FilterRowPosition = Syncfusion.WinForms.DataGrid.Enums.RowPosition.FixedTop;
            sfDataGrid1.Location = new Point(0, 59);
            sfDataGrid1.Name = "sfDataGrid1";
            sfDataGrid1.PreviewRowHeight = 42;
            sfDataGrid1.Size = new Size(1777, 893);
            sfDataGrid1.Style.BorderColor = Color.FromArgb(100, 100, 100);
            sfDataGrid1.Style.CheckBoxStyle.CheckedBackColor = Color.FromArgb(0, 120, 215);
            sfDataGrid1.Style.CheckBoxStyle.CheckedBorderColor = Color.FromArgb(0, 120, 215);
            sfDataGrid1.Style.CheckBoxStyle.IndeterminateBorderColor = Color.FromArgb(0, 120, 215);
            sfDataGrid1.Style.HyperlinkStyle.DefaultLinkColor = Color.FromArgb(0, 120, 215);
            sfDataGrid1.TabIndex = 3;
            sfDataGrid1.Text = "sfDataGrid1";
            sfDataGrid1.CellDoubleClick += sfDataGrid1_CellDoubleClick;
            // 
            // showColumnChooserBtn
            // 
            showColumnChooserBtn.Location = new Point(186, 19);
            showColumnChooserBtn.Name = "showColumnChooserBtn";
            showColumnChooserBtn.Size = new Size(112, 34);
            showColumnChooserBtn.TabIndex = 4;
            showColumnChooserBtn.Text = "Customize";
            toolTip1.SetToolTip(showColumnChooserBtn, "Customize Columns");
            showColumnChooserBtn.UseVisualStyleBackColor = true;
            showColumnChooserBtn.Click += showColumnChooserBtn_Click;
            // 
            // DisplayArticles
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(showColumnChooserBtn);
            Controls.Add(sfDataGrid1);
            Controls.Add(deleteBtn);
            Controls.Add(dupBtn);
            Controls.Add(newBtn);
            Name = "DisplayArticles";
            Size = new Size(1780, 952);
            Load += DisplayArticles_Load;
            ((System.ComponentModel.ISupportInitialize)sfDataGrid1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button newBtn;
        private Button dupBtn;
        private Button deleteBtn;
        private Syncfusion.WinForms.DataGrid.SfDataGrid sfDataGrid1;
        private ToolTip toolTip1;
        private Button showColumnChooserBtn;
    }
}
