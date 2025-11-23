namespace MiniERP
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuTabControl = new TabControl();
            generalPage = new TabPage();
            clientsBtn = new Button();
            articleBtn = new Button();
            documentPage = new TabPage();
            plBtn = new Button();
            invoiceBtn = new Button();
            quoteBtn = new Button();
            settingsPage = new TabPage();
            userBtn = new Button();
            generalBtn = new Button();
            contentTabControl = new TabControl();
            menuTabControl.SuspendLayout();
            generalPage.SuspendLayout();
            documentPage.SuspendLayout();
            settingsPage.SuspendLayout();
            SuspendLayout();
            // 
            // menuTabControl
            // 
            menuTabControl.Controls.Add(generalPage);
            menuTabControl.Controls.Add(documentPage);
            menuTabControl.Controls.Add(settingsPage);
            menuTabControl.Dock = DockStyle.Top;
            menuTabControl.Location = new Point(0, 0);
            menuTabControl.Name = "menuTabControl";
            menuTabControl.SelectedIndex = 0;
            menuTabControl.Size = new Size(1800, 136);
            menuTabControl.TabIndex = 0;
            // 
            // generalPage
            // 
            generalPage.Controls.Add(clientsBtn);
            generalPage.Controls.Add(articleBtn);
            generalPage.Location = new Point(4, 34);
            generalPage.Name = "generalPage";
            generalPage.Size = new Size(1792, 98);
            generalPage.TabIndex = 0;
            generalPage.Text = "General";
            generalPage.UseVisualStyleBackColor = true;
            // 
            // clientsBtn
            // 
            clientsBtn.Location = new Point(99, 3);
            clientsBtn.Name = "clientsBtn";
            clientsBtn.Size = new Size(90, 90);
            clientsBtn.TabIndex = 1;
            clientsBtn.Text = "Clients";
            clientsBtn.UseVisualStyleBackColor = true;
            // 
            // articleBtn
            // 
            articleBtn.Location = new Point(3, 3);
            articleBtn.Name = "articleBtn";
            articleBtn.Size = new Size(90, 90);
            articleBtn.TabIndex = 0;
            articleBtn.Text = "Articles";
            articleBtn.UseVisualStyleBackColor = true;
            articleBtn.Click += articleBtn_Click;
            // 
            // documentPage
            // 
            documentPage.Controls.Add(plBtn);
            documentPage.Controls.Add(invoiceBtn);
            documentPage.Controls.Add(quoteBtn);
            documentPage.Location = new Point(4, 34);
            documentPage.Name = "documentPage";
            documentPage.Size = new Size(1792, 98);
            documentPage.TabIndex = 1;
            documentPage.Text = "Documents";
            documentPage.UseVisualStyleBackColor = true;
            // 
            // plBtn
            // 
            plBtn.Location = new Point(195, 3);
            plBtn.Name = "plBtn";
            plBtn.Size = new Size(90, 90);
            plBtn.TabIndex = 2;
            plBtn.Text = "PL";
            plBtn.UseVisualStyleBackColor = true;
            // 
            // invoiceBtn
            // 
            invoiceBtn.Location = new Point(99, 3);
            invoiceBtn.Name = "invoiceBtn";
            invoiceBtn.Size = new Size(90, 90);
            invoiceBtn.TabIndex = 1;
            invoiceBtn.Text = "Invoice";
            invoiceBtn.UseVisualStyleBackColor = true;
            // 
            // quoteBtn
            // 
            quoteBtn.Location = new Point(3, 3);
            quoteBtn.Name = "quoteBtn";
            quoteBtn.Size = new Size(90, 90);
            quoteBtn.TabIndex = 0;
            quoteBtn.Text = "Quote";
            quoteBtn.UseVisualStyleBackColor = true;
            quoteBtn.Click += quoteBtn_Click;
            // 
            // settingsPage
            // 
            settingsPage.Controls.Add(userBtn);
            settingsPage.Controls.Add(generalBtn);
            settingsPage.Location = new Point(4, 34);
            settingsPage.Name = "settingsPage";
            settingsPage.Size = new Size(1792, 98);
            settingsPage.TabIndex = 2;
            settingsPage.Text = "Settings";
            settingsPage.UseVisualStyleBackColor = true;
            // 
            // userBtn
            // 
            userBtn.Location = new Point(99, 3);
            userBtn.Name = "userBtn";
            userBtn.Size = new Size(90, 90);
            userBtn.TabIndex = 1;
            userBtn.Text = "User";
            userBtn.UseVisualStyleBackColor = true;
            userBtn.Click += userBtn_Click;
            // 
            // generalBtn
            // 
            generalBtn.Location = new Point(3, 5);
            generalBtn.Name = "generalBtn";
            generalBtn.Size = new Size(90, 90);
            generalBtn.TabIndex = 0;
            generalBtn.Text = "General";
            generalBtn.UseVisualStyleBackColor = true;
            // 
            // contentTabControl
            // 
            contentTabControl.Dock = DockStyle.Fill;
            contentTabControl.Location = new Point(0, 136);
            contentTabControl.Name = "contentTabControl";
            contentTabControl.SelectedIndex = 0;
            contentTabControl.Size = new Size(1800, 792);
            contentTabControl.TabIndex = 1;
            contentTabControl.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1800, 928);
            Controls.Add(contentTabControl);
            Controls.Add(menuTabControl);
            Name = "Form1";
            Text = "MiniERP";
            menuTabControl.ResumeLayout(false);
            generalPage.ResumeLayout(false);
            documentPage.ResumeLayout(false);
            settingsPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl menuTabControl;
        private TabPage generalPage;
        private Button clientsBtn;
        private Button articleBtn;
        private TabPage documentPage;
        private TabPage settingsPage;
        private Button plBtn;
        private Button invoiceBtn;
        private Button quoteBtn;
        private Button userBtn;
        private Button generalBtn;
        private TabControl contentTabControl;
    }
}
