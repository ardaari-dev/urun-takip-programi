namespace UrunTakipProgrami.Side_Pages.FastSale_Screen
{
    partial class ReceiptSettings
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceiptSettings));
            guna2TabControl1 = new Guna.UI2.WinForms.Guna2TabControl();
            tabPage1 = new TabPage();
            saveCompanyNameButton = new Guna.UI2.WinForms.Guna2Button();
            tableLayoutPanel4 = new TableLayoutPanel();
            companyNameTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            label1 = new Label();
            guna2TabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // guna2TabControl1
            // 
            guna2TabControl1.Alignment = TabAlignment.Left;
            guna2TabControl1.Controls.Add(tabPage1);
            guna2TabControl1.Dock = DockStyle.Fill;
            guna2TabControl1.ItemSize = new Size(110, 40);
            guna2TabControl1.Location = new Point(0, 0);
            guna2TabControl1.Name = "guna2TabControl1";
            guna2TabControl1.SelectedIndex = 0;
            guna2TabControl1.Size = new Size(400, 251);
            guna2TabControl1.TabButtonHoverState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonHoverState.FillColor = Color.FromArgb(40, 52, 70);
            guna2TabControl1.TabButtonHoverState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonHoverState.ForeColor = Color.White;
            guna2TabControl1.TabButtonHoverState.InnerColor = Color.FromArgb(40, 52, 70);
            guna2TabControl1.TabButtonIdleState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonIdleState.FillColor = Color.FromArgb(33, 42, 57);
            guna2TabControl1.TabButtonIdleState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonIdleState.ForeColor = Color.FromArgb(156, 160, 167);
            guna2TabControl1.TabButtonIdleState.InnerColor = Color.FromArgb(33, 42, 57);
            guna2TabControl1.TabButtonSelectedState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonSelectedState.FillColor = Color.FromArgb(29, 37, 49);
            guna2TabControl1.TabButtonSelectedState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonSelectedState.ForeColor = Color.White;
            guna2TabControl1.TabButtonSelectedState.InnerColor = Color.FromArgb(76, 132, 255);
            guna2TabControl1.TabButtonSize = new Size(110, 40);
            guna2TabControl1.TabButtonTextAlign = HorizontalAlignment.Left;
            guna2TabControl1.TabIndex = 4;
            guna2TabControl1.TabMenuBackColor = Color.FromArgb(33, 42, 57);
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(saveCompanyNameButton);
            tabPage1.Controls.Add(tableLayoutPanel4);
            tabPage1.Location = new Point(114, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(282, 243);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "İsim Ayarları";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // saveCompanyNameButton
            // 
            saveCompanyNameButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            saveCompanyNameButton.BorderRadius = 5;
            saveCompanyNameButton.CustomizableEdges = customizableEdges1;
            saveCompanyNameButton.DisabledState.BorderColor = Color.DarkGray;
            saveCompanyNameButton.DisabledState.CustomBorderColor = Color.DarkGray;
            saveCompanyNameButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            saveCompanyNameButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            saveCompanyNameButton.FillColor = Color.FromArgb(18, 59, 101);
            saveCompanyNameButton.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            saveCompanyNameButton.ForeColor = Color.White;
            saveCompanyNameButton.Location = new Point(6, 190);
            saveCompanyNameButton.Name = "saveCompanyNameButton";
            saveCompanyNameButton.ShadowDecoration.CustomizableEdges = customizableEdges2;
            saveCompanyNameButton.Size = new Size(270, 45);
            saveCompanyNameButton.TabIndex = 13;
            saveCompanyNameButton.Text = "Kaydet";
            saveCompanyNameButton.Click += saveCompanyNameButton_Click;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(companyNameTextBox, 0, 1);
            tableLayoutPanel4.Controls.Add(label1, 0, 0);
            tableLayoutPanel4.Location = new Point(6, 12);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel4.Size = new Size(270, 70);
            tableLayoutPanel4.TabIndex = 10;
            // 
            // companyNameTextBox
            // 
            companyNameTextBox.BorderColor = Color.Gainsboro;
            companyNameTextBox.BorderRadius = 5;
            companyNameTextBox.CustomizableEdges = customizableEdges3;
            companyNameTextBox.DefaultText = "";
            companyNameTextBox.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            companyNameTextBox.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            companyNameTextBox.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            companyNameTextBox.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            companyNameTextBox.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            companyNameTextBox.Font = new Font("Segoe UI", 9.75F);
            companyNameTextBox.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            companyNameTextBox.Location = new Point(0, 25);
            companyNameTextBox.Margin = new Padding(0);
            companyNameTextBox.Name = "companyNameTextBox";
            companyNameTextBox.PlaceholderText = "";
            companyNameTextBox.SelectedText = "";
            companyNameTextBox.ShadowDecoration.CustomizableEdges = customizableEdges4;
            companyNameTextBox.Size = new Size(268, 45);
            companyNameTextBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(66, 17);
            label1.TabIndex = 7;
            label1.Text = "Şirket Adı";
            // 
            // ReceiptSettings
            // 
            AcceptButton = saveCompanyNameButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 251);
            Controls.Add(guna2TabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "ReceiptSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fiş Ayarları";
            Load += ReceiptSettings_Load;
            guna2TabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2TabControl guna2TabControl1;
        private TabPage tabPage1;
        private Guna.UI2.WinForms.Guna2Button saveCompanyNameButton;
        private TableLayoutPanel tableLayoutPanel4;
        private Guna.UI2.WinForms.Guna2TextBox companyNameTextBox;
        private Label label1;
    }
}