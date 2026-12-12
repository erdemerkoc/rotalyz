namespace rotalyz
{
    partial class CustomerPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerPage));
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblTotalPrice = new Label();
            cmbShopSelect = new ComboBox();
            btnCompleteTheOrder = new Button();
            listViewOrder = new ListView();
            groupBox2 = new GroupBox();
            cmbPiece = new ComboBox();
            btnCreateOrder = new Button();
            dgvShop = new DataGridView();
            groupBox3 = new GroupBox();
            lblOrderDuration = new Label();
            btnRefreshOrders = new Button();
            btnCancelledOrder = new Button();
            dgvOrder = new DataGridView();
            groupBox4 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShop).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 443);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTotalPrice);
            groupBox1.Controls.Add(cmbShopSelect);
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(223, 88);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Restoran Seç";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(6, 263);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(0, 15);
            lblTotalPrice.TabIndex = 5;
            // 
            // cmbShopSelect
            // 
            cmbShopSelect.FormattingEnabled = true;
            cmbShopSelect.Location = new Point(48, 34);
            cmbShopSelect.Name = "cmbShopSelect";
            cmbShopSelect.Size = new Size(121, 23);
            cmbShopSelect.TabIndex = 2;
            cmbShopSelect.SelectedIndexChanged += cmbShopSelect_SelectedIndexChanged;
            // 
            // btnCompleteTheOrder
            // 
            btnCompleteTheOrder.Location = new Point(90, 277);
            btnCompleteTheOrder.Name = "btnCompleteTheOrder";
            btnCompleteTheOrder.Size = new Size(133, 23);
            btnCompleteTheOrder.TabIndex = 3;
            btnCompleteTheOrder.Text = "Siparişi Tamamla";
            btnCompleteTheOrder.UseVisualStyleBackColor = true;
            btnCompleteTheOrder.Click += btnCompleteTheOrder_Click;
            // 
            // listViewOrder
            // 
            listViewOrder.Location = new Point(0, 22);
            listViewOrder.Name = "listViewOrder";
            listViewOrder.Size = new Size(223, 249);
            listViewOrder.TabIndex = 3;
            listViewOrder.UseCompatibleStateImageBehavior = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbPiece);
            groupBox2.Controls.Add(btnCreateOrder);
            groupBox2.Controls.Add(dgvShop);
            groupBox2.ForeColor = SystemColors.ControlText;
            groupBox2.Location = new Point(241, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(544, 587);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Restoranlar ve Ürünler";
            // 
            // cmbPiece
            // 
            cmbPiece.FormattingEnabled = true;
            cmbPiece.Location = new Point(376, 559);
            cmbPiece.Name = "cmbPiece";
            cmbPiece.Size = new Size(59, 23);
            cmbPiece.TabIndex = 2;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Location = new Point(441, 558);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(95, 23);
            btnCreateOrder.TabIndex = 1;
            btnCreateOrder.Text = "Sipariş Oluştur";
            btnCreateOrder.UseVisualStyleBackColor = true;
            btnCreateOrder.Click += btnCreateOrder_Click;
            // 
            // dgvShop
            // 
            dgvShop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvShop.Location = new Point(6, 22);
            dgvShop.Name = "dgvShop";
            dgvShop.Size = new Size(530, 525);
            dgvShop.TabIndex = 0;
            dgvShop.CellClick += dgvShop_CellClick;
            dgvShop.CellContentClick += dgvShop_CellContentClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblOrderDuration);
            groupBox3.Controls.Add(btnRefreshOrders);
            groupBox3.Controls.Add(btnCancelledOrder);
            groupBox3.Controls.Add(dgvOrder);
            groupBox3.ForeColor = SystemColors.ControlText;
            groupBox3.Location = new Point(791, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(677, 587);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Siparişler";
            // 
            // lblOrderDuration
            // 
            lblOrderDuration.AutoSize = true;
            lblOrderDuration.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOrderDuration.Location = new Point(6, 562);
            lblOrderDuration.Name = "lblOrderDuration";
            lblOrderDuration.Size = new Size(91, 15);
            lblOrderDuration.TabIndex = 3;
            lblOrderDuration.Text = "Sipariş Süresi: -";
            // 
            // btnRefreshOrders
            // 
            btnRefreshOrders.Location = new Point(501, 558);
            btnRefreshOrders.Name = "btnRefreshOrders";
            btnRefreshOrders.Size = new Size(75, 23);
            btnRefreshOrders.TabIndex = 2;
            btnRefreshOrders.Text = "Yenile";
            btnRefreshOrders.UseVisualStyleBackColor = true;
            btnRefreshOrders.Click += btnRefreshOrders_Click;
            // 
            // btnCancelledOrder
            // 
            btnCancelledOrder.Location = new Point(582, 558);
            btnCancelledOrder.Name = "btnCancelledOrder";
            btnCancelledOrder.Size = new Size(95, 23);
            btnCancelledOrder.TabIndex = 1;
            btnCancelledOrder.Text = "Siparişi İptal Et";
            btnCancelledOrder.UseVisualStyleBackColor = true;
            btnCancelledOrder.Click += btnCancelledOrder_Click;
            // 
            // dgvOrder
            // 
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(6, 22);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.Size = new Size(665, 530);
            dgvOrder.TabIndex = 0;
            dgvOrder.CellClick += dgvOrder_CellClick;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label1);
            groupBox4.Controls.Add(btnCompleteTheOrder);
            groupBox4.Controls.Add(listViewOrder);
            groupBox4.Location = new Point(12, 106);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(223, 493);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Sepet";
            // 
            // CustomerPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1480, 600);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CustomerPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rotalyz | Sipariş Ekranı";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvShop).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cmbShopSelect;
        private DataGridView dgvShop;
        private Button btnCreateOrder;
        private ListView listViewOrder;
        private ComboBox cmbPiece;
        private Button btnCompleteTheOrder;
        private Label lblTotalPrice;
        private GroupBox groupBox3;
        private Label lblOrderDuration;
        private Button btnRefreshOrders;
        private Button btnCancelledOrder;
        private DataGridView dgvOrder;
        private GroupBox groupBox4;
    }
}