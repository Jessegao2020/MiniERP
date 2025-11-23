namespace MiniERP.Views
{
    partial class QuotationDetails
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
            containerPanel = new Panel();
            discardBtn = new Button();
            groupBox2 = new GroupBox();
            paymentTermBox = new TextBox();
            deliveryDateBox = new TextBox();
            deliveryTermBox = new TextBox();
            validityDatePicker = new DateTimePicker();
            datePicker = new DateTimePicker();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            groupBox1 = new GroupBox();
            cityBox = new TextBox();
            postalBox = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            titleBox = new ComboBox();
            countryBox = new TextBox();
            streetBox = new TextBox();
            contactBox = new TextBox();
            CompanyBox = new TextBox();
            label1 = new Label();
            quotationNoBox = new TextBox();
            exportBtn = new Button();
            previewBtn = new Button();
            saveBtn = new Button();
            quotationItemGrid = new Syncfusion.WinForms.DataGrid.SfDataGrid();
            groupBox3 = new GroupBox();
            noteBox = new TextBox();
            groupBox4 = new GroupBox();
            suggestionListBox = new ListBox();
            moveDownBtn = new Button();
            moveUpBtn = new Button();
            articleDeleteBtn = new Button();
            articleDiscardBtn = new Button();
            articleSaveBtn = new Button();
            descriptionENTextbox = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            amountBox = new TextBox();
            unitComboBox = new ComboBox();
            quantityUpDown = new NumericUpDown();
            priceBox = new TextBox();
            articleNameBox = new TextBox();
            containerPanel.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)quotationItemGrid).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)quantityUpDown).BeginInit();
            SuspendLayout();
            // 
            // containerPanel
            // 
            containerPanel.AutoScroll = true;
            containerPanel.Controls.Add(discardBtn);
            containerPanel.Controls.Add(groupBox2);
            containerPanel.Controls.Add(groupBox1);
            containerPanel.Controls.Add(label1);
            containerPanel.Controls.Add(quotationNoBox);
            containerPanel.Controls.Add(exportBtn);
            containerPanel.Controls.Add(previewBtn);
            containerPanel.Controls.Add(saveBtn);
            containerPanel.Controls.Add(quotationItemGrid);
            containerPanel.Controls.Add(groupBox3);
            containerPanel.Controls.Add(groupBox4);
            containerPanel.Dock = DockStyle.Fill;
            containerPanel.Location = new Point(0, 0);
            containerPanel.Name = "containerPanel";
            containerPanel.Size = new Size(1816, 1042);
            containerPanel.TabIndex = 0;
            // 
            // discardBtn
            // 
            discardBtn.Location = new Point(64, 3);
            discardBtn.Name = "discardBtn";
            discardBtn.Size = new Size(40, 40);
            discardBtn.TabIndex = 12;
            discardBtn.Text = "D";
            discardBtn.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(paymentTermBox);
            groupBox2.Controls.Add(deliveryDateBox);
            groupBox2.Controls.Add(deliveryTermBox);
            groupBox2.Controls.Add(validityDatePicker);
            groupBox2.Controls.Add(datePicker);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(623, 94);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(448, 223);
            groupBox2.TabIndex = 18;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // paymentTermBox
            // 
            paymentTermBox.Location = new Point(135, 136);
            paymentTermBox.Name = "paymentTermBox";
            paymentTermBox.Size = new Size(303, 31);
            paymentTermBox.TabIndex = 9;
            // 
            // deliveryDateBox
            // 
            deliveryDateBox.Location = new Point(135, 99);
            deliveryDateBox.Name = "deliveryDateBox";
            deliveryDateBox.Size = new Size(303, 31);
            deliveryDateBox.TabIndex = 8;
            // 
            // deliveryTermBox
            // 
            deliveryTermBox.Location = new Point(135, 62);
            deliveryTermBox.Name = "deliveryTermBox";
            deliveryTermBox.Size = new Size(303, 31);
            deliveryTermBox.TabIndex = 7;
            // 
            // validityDatePicker
            // 
            validityDatePicker.CustomFormat = "yyyy-mm-dd HH:mm";
            validityDatePicker.Format = DateTimePickerFormat.Short;
            validityDatePicker.Location = new Point(135, 173);
            validityDatePicker.Name = "validityDatePicker";
            validityDatePicker.Size = new Size(149, 31);
            validityDatePicker.TabIndex = 6;
            // 
            // datePicker
            // 
            datePicker.CustomFormat = "yyyy-mm-dd HH:mm";
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(135, 27);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(149, 31);
            datePicker.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(53, 176);
            label11.Name = "label11";
            label11.Size = new Size(76, 25);
            label11.TabIndex = 4;
            label11.Text = "Valid Till";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 139);
            label10.Name = "label10";
            label10.Size = new Size(123, 25);
            label10.TabIndex = 3;
            label10.Text = "Payment Term";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 102);
            label9.Name = "label9";
            label9.Size = new Size(117, 25);
            label9.TabIndex = 2;
            label9.Text = "Delivery Date";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(11, 65);
            label8.Name = "label8";
            label8.Size = new Size(118, 25);
            label8.TabIndex = 1;
            label8.Text = "Delivery Term";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(80, 30);
            label7.Name = "label7";
            label7.Size = new Size(49, 25);
            label7.TabIndex = 0;
            label7.Text = "Date";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cityBox);
            groupBox1.Controls.Add(postalBox);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(titleBox);
            groupBox1.Controls.Add(countryBox);
            groupBox1.Controls.Add(streetBox);
            groupBox1.Controls.Add(contactBox);
            groupBox1.Controls.Add(CompanyBox);
            groupBox1.Location = new Point(18, 94);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(577, 223);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Contact Info";
            // 
            // cityBox
            // 
            cityBox.Location = new Point(444, 176);
            cityBox.Name = "cityBox";
            cityBox.Size = new Size(127, 31);
            cityBox.TabIndex = 11;
            // 
            // postalBox
            // 
            postalBox.Location = new Point(311, 176);
            postalBox.Name = "postalBox";
            postalBox.Size = new Size(127, 31);
            postalBox.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 179);
            label6.Name = "label6";
            label6.Size = new Size(166, 25);
            label6.TabIndex = 9;
            label6.Text = "Country-Postal-City";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(115, 142);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 8;
            label5.Text = "Street";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(99, 106);
            label4.Name = "label4";
            label4.Size = new Size(73, 25);
            label4.TabIndex = 7;
            label4.Text = "Contact";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(128, 68);
            label3.Name = "label3";
            label3.Size = new Size(44, 25);
            label3.TabIndex = 6;
            label3.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(83, 30);
            label2.Name = "label2";
            label2.Size = new Size(89, 25);
            label2.TabIndex = 5;
            label2.Text = "Company";
            // 
            // titleBox
            // 
            titleBox.FormattingEnabled = true;
            titleBox.Items.AddRange(new object[] { "Mr. ", "Ms. ", "Mrs. ", "Miss " });
            titleBox.Location = new Point(178, 64);
            titleBox.Name = "titleBox";
            titleBox.Size = new Size(148, 33);
            titleBox.TabIndex = 4;
            // 
            // countryBox
            // 
            countryBox.Location = new Point(178, 176);
            countryBox.Name = "countryBox";
            countryBox.Size = new Size(127, 31);
            countryBox.TabIndex = 3;
            // 
            // streetBox
            // 
            streetBox.Location = new Point(178, 139);
            streetBox.Name = "streetBox";
            streetBox.Size = new Size(393, 31);
            streetBox.TabIndex = 2;
            // 
            // contactBox
            // 
            contactBox.Location = new Point(178, 103);
            contactBox.Name = "contactBox";
            contactBox.Size = new Size(260, 31);
            contactBox.TabIndex = 1;
            // 
            // CompanyBox
            // 
            CompanyBox.Location = new Point(178, 27);
            CompanyBox.Name = "CompanyBox";
            CompanyBox.Size = new Size(393, 31);
            CompanyBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 60);
            label1.Name = "label1";
            label1.Size = new Size(126, 25);
            label1.TabIndex = 16;
            label1.Text = "Quotation No.";
            // 
            // quotationNoBox
            // 
            quotationNoBox.Location = new Point(156, 60);
            quotationNoBox.Name = "quotationNoBox";
            quotationNoBox.Size = new Size(237, 31);
            quotationNoBox.TabIndex = 15;
            // 
            // exportBtn
            // 
            exportBtn.Location = new Point(196, 3);
            exportBtn.Name = "exportBtn";
            exportBtn.Size = new Size(80, 40);
            exportBtn.TabIndex = 14;
            exportBtn.Text = "Export";
            exportBtn.UseVisualStyleBackColor = true;
            exportBtn.Click += exportBtn_Click;
            // 
            // previewBtn
            // 
            previewBtn.Location = new Point(110, 3);
            previewBtn.Name = "previewBtn";
            previewBtn.Size = new Size(80, 40);
            previewBtn.TabIndex = 13;
            previewBtn.Text = "Preview";
            previewBtn.UseVisualStyleBackColor = true;
            // 
            // saveBtn
            // 
            saveBtn.Location = new Point(18, 3);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(40, 40);
            saveBtn.TabIndex = 11;
            saveBtn.Text = "S";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // quotationItemGrid
            // 
            quotationItemGrid.AccessibleName = "Table";
            quotationItemGrid.AllowEditing = false;
            quotationItemGrid.AllowResizingColumns = true;
            quotationItemGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            quotationItemGrid.AutoGenerateColumns = false;
            quotationItemGrid.AutoSizeColumnsMode = Syncfusion.WinForms.DataGrid.Enums.AutoSizeColumnsMode.Fill;
            quotationItemGrid.Location = new Point(18, 693);
            quotationItemGrid.Name = "quotationItemGrid";
            quotationItemGrid.PreviewRowHeight = 42;
            quotationItemGrid.Size = new Size(1783, 327);
            quotationItemGrid.Style.BorderColor = Color.FromArgb(100, 100, 100);
            quotationItemGrid.Style.CheckBoxStyle.CheckedBackColor = Color.FromArgb(0, 120, 215);
            quotationItemGrid.Style.CheckBoxStyle.CheckedBorderColor = Color.FromArgb(0, 120, 215);
            quotationItemGrid.Style.CheckBoxStyle.IndeterminateBorderColor = Color.FromArgb(0, 120, 215);
            quotationItemGrid.Style.HyperlinkStyle.DefaultLinkColor = Color.FromArgb(0, 120, 215);
            quotationItemGrid.TabIndex = 21;
            quotationItemGrid.Text = "sfDataGrid1";
            quotationItemGrid.CellDoubleClick += quotationItemGrid_CellDoubleClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(noteBox);
            groupBox3.Location = new Point(18, 339);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1053, 101);
            groupBox3.TabIndex = 19;
            groupBox3.TabStop = false;
            groupBox3.Text = "Note";
            // 
            // noteBox
            // 
            noteBox.Location = new Point(7, 30);
            noteBox.Multiline = true;
            noteBox.Name = "noteBox";
            noteBox.Size = new Size(1036, 53);
            noteBox.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(suggestionListBox);
            groupBox4.Controls.Add(moveDownBtn);
            groupBox4.Controls.Add(moveUpBtn);
            groupBox4.Controls.Add(articleDeleteBtn);
            groupBox4.Controls.Add(articleDiscardBtn);
            groupBox4.Controls.Add(articleSaveBtn);
            groupBox4.Controls.Add(descriptionENTextbox);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(amountBox);
            groupBox4.Controls.Add(unitComboBox);
            groupBox4.Controls.Add(quantityUpDown);
            groupBox4.Controls.Add(priceBox);
            groupBox4.Controls.Add(articleNameBox);
            groupBox4.Location = new Point(18, 456);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1053, 231);
            groupBox4.TabIndex = 20;
            groupBox4.TabStop = false;
            groupBox4.Text = "Article";
            // 
            // suggestionListBox
            // 
            suggestionListBox.FormattingEnabled = true;
            suggestionListBox.ItemHeight = 25;
            suggestionListBox.Location = new Point(7, 86);
            suggestionListBox.Name = "suggestionListBox";
            suggestionListBox.Size = new Size(345, 154);
            suggestionListBox.TabIndex = 16;
            suggestionListBox.Visible = false;
            suggestionListBox.SelectedValueChanged += suggestionListBox_SelectedValueChanged;
            // 
            // moveDownBtn
            // 
            moveDownBtn.Location = new Point(374, 176);
            moveDownBtn.Name = "moveDownBtn";
            moveDownBtn.Size = new Size(88, 34);
            moveDownBtn.TabIndex = 15;
            moveDownBtn.Text = "▼";
            moveDownBtn.UseVisualStyleBackColor = true;
            // 
            // moveUpBtn
            // 
            moveUpBtn.Location = new Point(282, 176);
            moveUpBtn.Name = "moveUpBtn";
            moveUpBtn.Size = new Size(88, 34);
            moveUpBtn.TabIndex = 14;
            moveUpBtn.Text = "▲";
            moveUpBtn.UseVisualStyleBackColor = true;
            // 
            // articleDeleteBtn
            // 
            articleDeleteBtn.Location = new Point(190, 176);
            articleDeleteBtn.Name = "articleDeleteBtn";
            articleDeleteBtn.Size = new Size(88, 34);
            articleDeleteBtn.TabIndex = 13;
            articleDeleteBtn.Text = "Delete";
            articleDeleteBtn.UseVisualStyleBackColor = true;
            articleDeleteBtn.Click += articleDeleteBtn_Click;
            // 
            // articleDiscardBtn
            // 
            articleDiscardBtn.Location = new Point(98, 176);
            articleDiscardBtn.Name = "articleDiscardBtn";
            articleDiscardBtn.Size = new Size(88, 34);
            articleDiscardBtn.TabIndex = 12;
            articleDiscardBtn.Text = "Discard";
            articleDiscardBtn.UseVisualStyleBackColor = true;
            articleDiscardBtn.Click += articleDiscardBtn_Click;
            // 
            // articleSaveBtn
            // 
            articleSaveBtn.Location = new Point(6, 176);
            articleSaveBtn.Name = "articleSaveBtn";
            articleSaveBtn.Size = new Size(88, 34);
            articleSaveBtn.TabIndex = 11;
            articleSaveBtn.Text = "Save";
            articleSaveBtn.UseVisualStyleBackColor = true;
            articleSaveBtn.Click += articleSaveBtn_Click;
            // 
            // descriptionENTextbox
            // 
            descriptionENTextbox.Location = new Point(6, 92);
            descriptionENTextbox.Multiline = true;
            descriptionENTextbox.Name = "descriptionENTextbox";
            descriptionENTextbox.Size = new Size(459, 78);
            descriptionENTextbox.TabIndex = 10;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(734, 27);
            label16.Name = "label16";
            label16.Size = new Size(77, 25);
            label16.TabIndex = 9;
            label16.Text = "Amount";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(623, 25);
            label15.Name = "label15";
            label15.Size = new Size(44, 25);
            label15.TabIndex = 8;
            label15.Text = "Unit";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(490, 27);
            label14.Name = "label14";
            label14.Size = new Size(80, 25);
            label14.TabIndex = 7;
            label14.Text = "Quantity";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(416, 27);
            label13.Name = "label13";
            label13.Size = new Size(49, 25);
            label13.TabIndex = 6;
            label13.Text = "Price";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(153, 27);
            label12.Name = "label12";
            label12.Size = new Size(59, 25);
            label12.TabIndex = 5;
            label12.Text = "Name";
            // 
            // amountBox
            // 
            amountBox.Location = new Point(673, 55);
            amountBox.Name = "amountBox";
            amountBox.Size = new Size(138, 31);
            amountBox.TabIndex = 4;
            // 
            // unitComboBox
            // 
            unitComboBox.FormattingEnabled = true;
            unitComboBox.Items.AddRange(new object[] { "PCS" });
            unitComboBox.Location = new Point(576, 53);
            unitComboBox.Name = "unitComboBox";
            unitComboBox.Size = new Size(91, 33);
            unitComboBox.TabIndex = 3;
            // 
            // quantityUpDown
            // 
            quantityUpDown.Location = new Point(471, 55);
            quantityUpDown.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            quantityUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            quantityUpDown.Name = "quantityUpDown";
            quantityUpDown.Size = new Size(99, 31);
            quantityUpDown.TabIndex = 2;
            quantityUpDown.TextAlign = HorizontalAlignment.Right;
            quantityUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            quantityUpDown.ValueChanged += quantityUpDown_ValueChanged;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(358, 55);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(107, 31);
            priceBox.TabIndex = 1;
            priceBox.TextChanged += priceBox_TextChanged;
            // 
            // articleNameBox
            // 
            articleNameBox.Location = new Point(6, 55);
            articleNameBox.Name = "articleNameBox";
            articleNameBox.Size = new Size(346, 31);
            articleNameBox.TabIndex = 0;
            articleNameBox.TextChanged += articleNameBox_TextChanged;
            // 
            // QuotationDetails
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(containerPanel);
            Name = "QuotationDetails";
            Size = new Size(1816, 1042);
            Load += QuotationDetails_Load;
            containerPanel.ResumeLayout(false);
            containerPanel.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)quotationItemGrid).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)quantityUpDown).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel containerPanel;
        private Button discardBtn;
        private GroupBox groupBox2;
        private TextBox paymentTermBox;
        private TextBox deliveryDateBox;
        private TextBox deliveryTermBox;
        private DateTimePicker validityDatePicker;
        private DateTimePicker datePicker;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private GroupBox groupBox1;
        private TextBox cityBox;
        private TextBox postalBox;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox titleBox;
        private TextBox countryBox;
        private TextBox streetBox;
        private TextBox contactBox;
        private TextBox CompanyBox;
        private Label label1;
        private TextBox quotationNoBox;
        private Button exportBtn;
        private Button previewBtn;
        private Button saveBtn;
        private Syncfusion.WinForms.DataGrid.SfDataGrid quotationItemGrid;
        private GroupBox groupBox3;
        private TextBox noteBox;
        private GroupBox groupBox4;
        private ListBox suggestionListBox;
        private Button moveDownBtn;
        private Button moveUpBtn;
        private Button articleDeleteBtn;
        private Button articleDiscardBtn;
        private Button articleSaveBtn;
        private TextBox descriptionENTextbox;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private TextBox amountBox;
        private ComboBox unitComboBox;
        private NumericUpDown quantityUpDown;
        private TextBox priceBox;
        private TextBox articleNameBox;
    }
}
