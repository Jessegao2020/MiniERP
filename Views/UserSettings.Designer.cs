namespace MiniERP.Views
{
    partial class UserSettings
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
            groupBox1 = new GroupBox();
            userCodeComboBox = new ComboBox();
            editBtn = new Button();
            saveBtn = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            userPhoneTextBox = new TextBox();
            userEmailTextBox = new TextBox();
            userNameTextBox = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(userCodeComboBox);
            groupBox1.Controls.Add(editBtn);
            groupBox1.Controls.Add(saveBtn);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(userPhoneTextBox);
            groupBox1.Controls.Add(userEmailTextBox);
            groupBox1.Controls.Add(userNameTextBox);
            groupBox1.Location = new Point(47, 32);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(337, 254);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Info Displayed on Quotation";
            // 
            // userCodeComboBox
            // 
            userCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            userCodeComboBox.FormattingEnabled = true;
            userCodeComboBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            userCodeComboBox.Location = new Point(100, 149);
            userCodeComboBox.Name = "userCodeComboBox";
            userCodeComboBox.Size = new Size(190, 33);
            userCodeComboBox.TabIndex = 10;
            // 
            // editBtn
            // 
            editBtn.Location = new Point(200, 194);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(90, 34);
            editBtn.TabIndex = 9;
            editBtn.Text = "Edt";
            editBtn.UseVisualStyleBackColor = true;
            // 
            // saveBtn
            // 
            saveBtn.Location = new Point(100, 194);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(90, 34);
            saveBtn.TabIndex = 8;
            saveBtn.Text = "Save";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 152);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 7;
            label4.Text = "Code";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 115);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 6;
            label3.Text = "Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 78);
            label2.Name = "label2";
            label2.Size = new Size(54, 25);
            label2.TabIndex = 5;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 41);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // userPhoneTextBox
            // 
            userPhoneTextBox.Location = new Point(100, 112);
            userPhoneTextBox.Name = "userPhoneTextBox";
            userPhoneTextBox.Size = new Size(190, 31);
            userPhoneTextBox.TabIndex = 2;
            // 
            // userEmailTextBox
            // 
            userEmailTextBox.Location = new Point(100, 75);
            userEmailTextBox.Name = "userEmailTextBox";
            userEmailTextBox.Size = new Size(190, 31);
            userEmailTextBox.TabIndex = 1;
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(100, 38);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(190, 31);
            userNameTextBox.TabIndex = 0;
            // 
            // UserSettings
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Name = "UserSettings";
            Size = new Size(1529, 880);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;        
        private TextBox userPhoneTextBox;
        private TextBox userEmailTextBox;
        private TextBox userNameTextBox;
        private ComboBox userCodeComboBox;
        private Button editBtn;
        private Button saveBtn;
    }
}
