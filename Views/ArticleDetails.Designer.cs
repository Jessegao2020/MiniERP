namespace MiniERP.Views
{
    partial class ArticleDetails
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
            saveBtn = new Button();
            discardBtn = new Button();
            toolTip1 = new ToolTip(components);
            productCategoryCb = new ComboBox();
            articleNameBox = new TextBox();
            articleNameENBox = new TextBox();
            priceBox = new TextBox();
            minPriceBox = new TextBox();
            usdPriceBox = new TextBox();
            minUSDPriceBox = new TextBox();
            specificationBox = new TextBox();
            descriptionBox = new TextBox();
            discountBox = new TextBox();
            descriptionENBox = new TextBox();
            noteBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            SuspendLayout();
            // 
            // saveBtn
            // 
            saveBtn.Location = new Point(3, 3);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(50, 40);
            saveBtn.TabIndex = 0;
            saveBtn.TabStop = false;
            saveBtn.Text = "S";
            toolTip1.SetToolTip(saveBtn, "Save");
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // discardBtn
            // 
            discardBtn.Location = new Point(59, 3);
            discardBtn.Name = "discardBtn";
            discardBtn.Size = new Size(50, 40);
            discardBtn.TabIndex = 1;
            discardBtn.TabStop = false;
            discardBtn.Text = "D";
            toolTip1.SetToolTip(discardBtn, "Discard");
            discardBtn.UseVisualStyleBackColor = true;
            // 
            // productCategoryCb
            // 
            productCategoryCb.DropDownStyle = ComboBoxStyle.DropDownList;
            productCategoryCb.FormattingEnabled = true;
            productCategoryCb.Items.AddRange(new object[] { "", "核心板", "开发板", "配件包", "控制单元", "模块", "屏幕" });
            productCategoryCb.Location = new Point(137, 59);
            productCategoryCb.Name = "productCategoryCb";
            productCategoryCb.Size = new Size(166, 33);
            productCategoryCb.TabIndex = 2;
            // 
            // articleNameBox
            // 
            articleNameBox.Location = new Point(137, 98);
            articleNameBox.Name = "articleNameBox";
            articleNameBox.Size = new Size(382, 31);
            articleNameBox.TabIndex = 3;
            // 
            // articleNameENBox
            // 
            articleNameENBox.Location = new Point(525, 98);
            articleNameENBox.Name = "articleNameENBox";
            articleNameENBox.Size = new Size(382, 31);
            articleNameENBox.TabIndex = 13;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(137, 135);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(97, 31);
            priceBox.TabIndex = 4;
            priceBox.TextChanged += priceBox_TextChanged;
            // 
            // minPriceBox
            // 
            minPriceBox.Location = new Point(418, 135);
            minPriceBox.Name = "minPriceBox";
            minPriceBox.Size = new Size(101, 31);
            minPriceBox.TabIndex = 5;
            // 
            // usdPriceBox
            // 
            usdPriceBox.Enabled = false;
            usdPriceBox.Location = new Point(137, 172);
            usdPriceBox.Name = "usdPriceBox";
            usdPriceBox.Size = new Size(97, 31);
            usdPriceBox.TabIndex = 7;
            usdPriceBox.TabStop = false;
            // 
            // minUSDPriceBox
            // 
            minUSDPriceBox.Enabled = false;
            minUSDPriceBox.Location = new Point(418, 172);
            minUSDPriceBox.Name = "minUSDPriceBox";
            minUSDPriceBox.Size = new Size(101, 31);
            minUSDPriceBox.TabIndex = 8;
            minUSDPriceBox.TabStop = false;
            // 
            // specificationBox
            // 
            specificationBox.Location = new Point(137, 209);
            specificationBox.Multiline = true;
            specificationBox.Name = "specificationBox";
            specificationBox.Size = new Size(382, 86);
            specificationBox.TabIndex = 9;
            // 
            // descriptionBox
            // 
            descriptionBox.Location = new Point(137, 301);
            descriptionBox.Multiline = true;
            descriptionBox.Name = "descriptionBox";
            descriptionBox.Size = new Size(382, 148);
            descriptionBox.TabIndex = 10;
            // 
            // discountBox
            // 
            discountBox.Location = new Point(137, 455);
            discountBox.Multiline = true;
            discountBox.Name = "discountBox";
            discountBox.Size = new Size(382, 104);
            discountBox.TabIndex = 11;
            // 
            // descriptionENBox
            // 
            descriptionENBox.Location = new Point(525, 301);
            descriptionENBox.Multiline = true;
            descriptionENBox.Name = "descriptionENBox";
            descriptionENBox.Size = new Size(382, 148);
            descriptionENBox.TabIndex = 14;
            // 
            // noteBox
            // 
            noteBox.Location = new Point(137, 565);
            noteBox.Multiline = true;
            noteBox.Name = "noteBox";
            noteBox.Size = new Size(382, 104);
            noteBox.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 101);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 15;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 138);
            label2.Name = "label2";
            label2.Size = new Size(116, 25);
            label2.TabIndex = 16;
            label2.Text = "CNY Untaxed";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 175);
            label3.Name = "label3";
            label3.Size = new Size(117, 25);
            label3.TabIndex = 17;
            label3.Text = "USD Untaxed";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 240);
            label4.Name = "label4";
            label4.Size = new Size(112, 25);
            label4.TabIndex = 18;
            label4.Text = "Specification";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 363);
            label5.Name = "label5";
            label5.Size = new Size(102, 25);
            label5.TabIndex = 19;
            label5.Text = "Description";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(49, 495);
            label6.Name = "label6";
            label6.Size = new Size(82, 25);
            label6.TabIndex = 20;
            label6.Text = "Discount";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(80, 605);
            label7.Name = "label7";
            label7.Size = new Size(51, 25);
            label7.TabIndex = 21;
            label7.Text = "Note";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(257, 138);
            label8.Name = "label8";
            label8.Size = new Size(155, 25);
            label8.TabIndex = 22;
            label8.Text = "Min. CNY Untaxed";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(256, 175);
            label9.Name = "label9";
            label9.Size = new Size(156, 25);
            label9.TabIndex = 23;
            label9.Text = "Min. USD Untaxed";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(699, 70);
            label10.Name = "label10";
            label10.Size = new Size(34, 25);
            label10.TabIndex = 24;
            label10.Text = "EN";
            // 
            // ArticleDetails
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(noteBox);
            Controls.Add(descriptionENBox);
            Controls.Add(discountBox);
            Controls.Add(descriptionBox);
            Controls.Add(specificationBox);
            Controls.Add(minUSDPriceBox);
            Controls.Add(usdPriceBox);
            Controls.Add(minPriceBox);
            Controls.Add(priceBox);
            Controls.Add(articleNameENBox);
            Controls.Add(articleNameBox);
            Controls.Add(productCategoryCb);
            Controls.Add(discardBtn);
            Controls.Add(saveBtn);
            Name = "ArticleDetails";
            Size = new Size(1816, 993);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button saveBtn;
        private Button discardBtn;
        private ToolTip toolTip1;
        private ComboBox productCategoryCb;
        private TextBox articleNameBox;
        private TextBox articleNameENBox;
        private TextBox priceBox;
        private TextBox minPriceBox;
        private TextBox usdPriceBox;
        private TextBox minUSDPriceBox;
        private TextBox specificationBox;
        private TextBox descriptionBox;
        private TextBox discountBox;
        private TextBox descriptionENBox;
        private TextBox noteBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}
