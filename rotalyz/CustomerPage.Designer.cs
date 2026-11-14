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
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblTotalPrice = new Label();
            btnCompleteTheOrder = new Button();
            label2 = new Label();
            listViewOrder = new ListView();
            cmbShopSelect = new ComboBox();
            groupBox2 = new GroupBox();
            cmbPiece = new ComboBox();
            btnCreateOrder = new Button();
            dgvShop = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShop).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 396);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTotalPrice);
            groupBox1.Controls.Add(btnCompleteTheOrder);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(listViewOrder);
            groupBox1.Controls.Add(cmbShopSelect);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(223, 426);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(6, 263);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(0, 15);
            lblTotalPrice.TabIndex = 5;
            // 
            // btnCompleteTheOrder
            // 
            btnCompleteTheOrder.Location = new Point(90, 259);
            btnCompleteTheOrder.Name = "btnCompleteTheOrder";
            btnCompleteTheOrder.Size = new Size(133, 23);
            btnCompleteTheOrder.TabIndex = 3;
            btnCompleteTheOrder.Text = "Siparişi Tamamla";
            btnCompleteTheOrder.UseVisualStyleBackColor = true;
            btnCompleteTheOrder.Click += btnCompleteTheOrder_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 73);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 4;
            label2.Text = "Sipariş Listesi";
            // 
            // listViewOrder
            // 
            listViewOrder.Location = new Point(0, 91);
            listViewOrder.Name = "listViewOrder";
            listViewOrder.Size = new Size(223, 162);
            listViewOrder.TabIndex = 3;
            listViewOrder.UseCompatibleStateImageBehavior = false;
            // 
            // cmbShopSelect
            // 
            cmbShopSelect.FormattingEnabled = true;
            cmbShopSelect.Location = new Point(48, 33);
            cmbShopSelect.Name = "cmbShopSelect";
            cmbShopSelect.Size = new Size(121, 23);
            cmbShopSelect.TabIndex = 2;
            cmbShopSelect.SelectedIndexChanged += cmbShopSelect_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbPiece);
            groupBox2.Controls.Add(btnCreateOrder);
            groupBox2.Controls.Add(dgvShop);
            groupBox2.Location = new Point(241, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(547, 426);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // cmbPiece
            // 
            cmbPiece.FormattingEnabled = true;
            cmbPiece.Location = new Point(381, 398);
            cmbPiece.Name = "cmbPiece";
            cmbPiece.Size = new Size(59, 23);
            cmbPiece.TabIndex = 2;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Location = new Point(446, 397);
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
            dgvShop.Size = new Size(535, 364);
            dgvShop.TabIndex = 0;
            dgvShop.CellClick += dgvShop_CellClick;
            dgvShop.CellContentClick += dgvShop_CellContentClick;
            // 
            // CustomerPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CustomerPage";
            Text = "CustomerPage";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvShop).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cmbShopSelect;
        private DataGridView dgvShop;
        private Button btnCreateOrder;
        private Label label2;
        private ListView listViewOrder;
        private ComboBox cmbPiece;
        private Button btnCompleteTheOrder;
        private Label lblTotalPrice;
    }
}