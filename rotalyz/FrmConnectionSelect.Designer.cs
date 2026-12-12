namespace rotalyz
{
    partial class FrmConnectionSelect
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pictureLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnLocal = new Button();
            btnRemote = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureLogo).BeginInit();
            SuspendLayout();
            // 
            // pictureLogo
            // 
            pictureLogo.Image = Properties.Resources.RotalyzImage;
            pictureLogo.Location = new Point(182, 16);
            pictureLogo.Name = "pictureLogo";
            pictureLogo.Size = new Size(96, 96);
            pictureLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureLogo.TabIndex = 0;
            pictureLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Orange;
            lblTitle.Location = new Point(20, 118);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 34);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Veritabanı Bağlantısı Seçin";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(20, 154);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(420, 24);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Başlangıç için bağlantı ortamını seçin:";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLocal
            // 
            btnLocal.BackColor = Color.WhiteSmoke;
            btnLocal.Cursor = Cursors.Hand;
            btnLocal.FlatAppearance.BorderColor = Color.LightGray;
            btnLocal.FlatStyle = FlatStyle.Flat;
            btnLocal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLocal.ForeColor = Color.FromArgb(45, 45, 48);
            btnLocal.Location = new Point(40, 192);
            btnLocal.Name = "btnLocal";
            btnLocal.Size = new Size(380, 54);
            btnLocal.TabIndex = 3;
            btnLocal.Text = "Local Bağlantı (Yerel SQL Server)";
            btnLocal.UseVisualStyleBackColor = false;
            btnLocal.Click += btnLocal_Click;
            // 
            // btnRemote
            // 
            btnRemote.BackColor = Color.Orange;
            btnRemote.Cursor = Cursors.Hand;
            btnRemote.FlatAppearance.BorderColor = Color.DarkOrange;
            btnRemote.FlatStyle = FlatStyle.Flat;
            btnRemote.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRemote.ForeColor = Color.White;
            btnRemote.Location = new Point(40, 258);
            btnRemote.Name = "btnRemote";
            btnRemote.Size = new Size(380, 54);
            btnRemote.TabIndex = 4;
            btnRemote.Text = "Remote Bağlantı (Uzak MySQL - rotalyz)";
            btnRemote.UseVisualStyleBackColor = false;
            btnRemote.Click += btnRemote_Click;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(20, 322);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(420, 28);
            lblStatus.TabIndex = 5;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmConnectionSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(460, 362);
            Controls.Add(lblStatus);
            Controls.Add(btnRemote);
            Controls.Add(btnLocal);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(pictureLogo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConnectionSelect";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rotalyz | Bağlantı Seçimi";
            Load += FrmConnectionSelect_Load;
            ((System.ComponentModel.ISupportInitialize)pictureLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnLocal;
        private Button btnRemote;
        private Label lblStatus;
    }
}
