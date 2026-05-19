namespace UrunTakipProgrami
{
    partial class NoNetwork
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NoNetwork));
            label1 = new Label();
            label2 = new Label();
            networkAgainButton = new Guna.UI2.WinForms.Guna2GradientButton();
            appExitButton = new Guna.UI2.WinForms.Guna2GradientButton();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(220, 53, 69);
            label1.Location = new Point(31, 7);
            label1.Name = "label1";
            label1.Size = new Size(372, 37);
            label1.TabIndex = 1;
            label1.Text = "İNTERNET BAĞLANTISI YOK";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 8F);
            label2.Location = new Point(24, 12);
            label2.Name = "label2";
            label2.Size = new Size(385, 32);
            label2.TabIndex = 2;
            label2.Text = "Uygulamaya erişim için aktif bir internet bağlantısı gereklidir. \r\nLütfen ağ ayarlarınızı kontrol edip tekrar deneyin.";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // networkAgainButton
            // 
            networkAgainButton.Anchor = AnchorStyles.None;
            networkAgainButton.BorderRadius = 15;
            networkAgainButton.CustomizableEdges = customizableEdges1;
            networkAgainButton.DisabledState.BorderColor = Color.DarkGray;
            networkAgainButton.DisabledState.CustomBorderColor = Color.DarkGray;
            networkAgainButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            networkAgainButton.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            networkAgainButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            networkAgainButton.FillColor = Color.FromArgb(0, 120, 212);
            networkAgainButton.FillColor2 = Color.FromArgb(0, 174, 239);
            networkAgainButton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            networkAgainButton.ForeColor = Color.White;
            networkAgainButton.Location = new Point(61, 7);
            networkAgainButton.Margin = new Padding(3, 4, 3, 4);
            networkAgainButton.Name = "networkAgainButton";
            networkAgainButton.ShadowDecoration.CustomizableEdges = customizableEdges2;
            networkAgainButton.Size = new Size(141, 45);
            networkAgainButton.TabIndex = 3;
            networkAgainButton.Text = "Tekrar Dene";
            networkAgainButton.Click += networkAgainButton_Click;
            // 
            // appExitButton
            // 
            appExitButton.Anchor = AnchorStyles.None;
            appExitButton.BorderColor = Color.FromArgb(64, 64, 64);
            appExitButton.BorderRadius = 15;
            appExitButton.BorderThickness = 1;
            appExitButton.CustomizableEdges = customizableEdges3;
            appExitButton.DisabledState.BorderColor = Color.DarkGray;
            appExitButton.DisabledState.CustomBorderColor = Color.DarkGray;
            appExitButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            appExitButton.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            appExitButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            appExitButton.FillColor = Color.White;
            appExitButton.FillColor2 = Color.White;
            appExitButton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            appExitButton.ForeColor = Color.FromArgb(64, 64, 64);
            appExitButton.Location = new Point(232, 7);
            appExitButton.Margin = new Padding(3, 4, 3, 4);
            appExitButton.Name = "appExitButton";
            appExitButton.ShadowDecoration.CustomizableEdges = customizableEdges4;
            appExitButton.Size = new Size(141, 45);
            appExitButton.TabIndex = 4;
            appExitButton.Text = "Kapat";
            appExitButton.Click += appExitButton_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Location = new Point(14, 265);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(434, 51);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label2, 0, 0);
            tableLayoutPanel3.Location = new Point(14, 320);
            tableLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(434, 57);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel4.ColumnCount = 4;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
            tableLayoutPanel4.Controls.Add(networkAgainButton, 1, 0);
            tableLayoutPanel4.Controls.Add(appExitButton, 2, 0);
            tableLayoutPanel4.Location = new Point(14, 441);
            tableLayoutPanel4.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(434, 60);
            tableLayoutPanel4.TabIndex = 8;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel5.BackColor = Color.Transparent;
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(label3, 0, 0);
            tableLayoutPanel5.Location = new Point(14, 501);
            tableLayoutPanel5.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(434, 52);
            tableLayoutPanel5.TabIndex = 9;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 8F);
            label3.ForeColor = SystemColors.ButtonShadow;
            label3.Location = new Point(14, 18);
            label3.Name = "label3";
            label3.Size = new Size(405, 16);
            label3.TabIndex = 2;
            label3.Text = "© 2025 Visual Yazılım Tüm Hakları Saklıdır. | Pixel Envanter v1.0";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = Properties.Resources.noInternet;
            pictureBox1.Location = new Point(141, 32);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel1.Location = new Point(14, 36);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(434, 224);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // NoNetwork
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 553);
            Controls.Add(tableLayoutPanel5);
            Controls.Add(tableLayoutPanel4);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "NoNetwork";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pixel Envanter - No Network";
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2GradientButton networkAgainButton;
        private Guna.UI2.WinForms.Guna2GradientButton appExitButton;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private Label label3;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel1;
    }
}