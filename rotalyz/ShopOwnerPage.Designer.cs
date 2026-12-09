namespace rotalyz
{
    partial class ShopOwnerPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShopOwnerPage));
            txtBoxShopName = new TextBox();
            btnShopCreate = new Button();
            label2 = new Label();
            groupBox1 = new GroupBox();
            txtBoxCoordinate = new TextBox();
            label5 = new Label();
            groupBox2 = new GroupBox();
            cmbShopSelect = new ComboBox();
            groupBox3 = new GroupBox();
            btnProductDelete = new Button();
            dgvProductList = new DataGridView();
            btnProductUpdate = new Button();
            groupBox4 = new GroupBox();
            label4 = new Label();
            txtBoxProductPrice = new TextBox();
            label3 = new Label();
            label1 = new Label();
            txtBoxProductStock = new TextBox();
            txtBoxProductName = new TextBox();
            btnProductadd = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductList).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // txtBoxShopName
            // 
            txtBoxShopName.Location = new Point(6, 43);
            txtBoxShopName.Name = "txtBoxShopName";
            txtBoxShopName.Size = new Size(100, 23);
            txtBoxShopName.TabIndex = 0;
            // 
            // btnShopCreate
            // 
            btnShopCreate.Location = new Point(6, 81);
            btnShopCreate.Name = "btnShopCreate";
            btnShopCreate.Size = new Size(100, 23);
            btnShopCreate.TabIndex = 2;
            btnShopCreate.Text = "Dükkan Oluştur";
            btnShopCreate.UseVisualStyleBackColor = true;
            btnShopCreate.Click += btnShopCreate_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 25);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 4;
            label2.Text = "Dükkan Adı";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBoxCoordinate);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtBoxShopName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnShopCreate);
            groupBox1.Location = new Point(12, 83);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(239, 117);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dükkan Oluştur";
            // 
            // txtBoxCoordinate
            // 
            txtBoxCoordinate.Location = new Point(124, 43);
            txtBoxCoordinate.Name = "txtBoxCoordinate";
            txtBoxCoordinate.Size = new Size(100, 23);
            txtBoxCoordinate.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(124, 25);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 5;
            label5.Text = "Dükkan Koordinatı";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbShopSelect);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(239, 65);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dükkan Seçimi";
            // 
            // cmbShopSelect
            // 
            cmbShopSelect.FormattingEnabled = true;
            cmbShopSelect.Location = new Point(58, 22);
            cmbShopSelect.Name = "cmbShopSelect";
            cmbShopSelect.Size = new Size(121, 23);
            cmbShopSelect.TabIndex = 0;
            cmbShopSelect.SelectedIndexChanged += cmbShopSelect_SelectedIndexChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnProductDelete);
            groupBox3.Controls.Add(dgvProductList);
            groupBox3.Controls.Add(btnProductUpdate);
            groupBox3.Location = new Point(283, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(944, 426);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Liste";
            // 
            // btnProductDelete
            // 
            btnProductDelete.Location = new Point(839, 71);
            btnProductDelete.Name = "btnProductDelete";
            btnProductDelete.Size = new Size(75, 23);
            btnProductDelete.TabIndex = 8;
            btnProductDelete.Text = "Sil";
            btnProductDelete.UseVisualStyleBackColor = true;
            btnProductDelete.Click += btnProductDelete_Click;
            // 
            // dgvProductList
            // 
            dgvProductList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductList.Location = new Point(27, 22);
            dgvProductList.Name = "dgvProductList";
            dgvProductList.Size = new Size(787, 398);
            dgvProductList.TabIndex = 0;
            dgvProductList.CellClick += dgvProductList_CellContentClick;
            dgvProductList.CellContentClick += dgvProductList_CellContentClick;
            // 
            // btnProductUpdate
            // 
            btnProductUpdate.Location = new Point(839, 42);
            btnProductUpdate.Name = "btnProductUpdate";
            btnProductUpdate.Size = new Size(75, 23);
            btnProductUpdate.TabIndex = 3;
            btnProductUpdate.Text = "Güncelle";
            btnProductUpdate.UseVisualStyleBackColor = true;
            btnProductUpdate.Click += btnProductUpdate_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(txtBoxProductPrice);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(label1);
            groupBox4.Controls.Add(txtBoxProductStock);
            groupBox4.Controls.Add(txtBoxProductName);
            groupBox4.Controls.Add(btnProductadd);
            groupBox4.Location = new Point(12, 206);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(239, 232);
            groupBox4.TabIndex = 9;
            groupBox4.TabStop = false;
            groupBox4.Text = "Ürün Ekle";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 141);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 7;
            label4.Text = "Ürün Fiyatı";
            // 
            // txtBoxProductPrice
            // 
            txtBoxProductPrice.Location = new Point(6, 159);
            txtBoxProductPrice.Name = "txtBoxProductPrice";
            txtBoxProductPrice.Size = new Size(100, 23);
            txtBoxProductPrice.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 84);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 5;
            label3.Text = "Ürün Stoğu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 4;
            label1.Text = "Ürün Adı";
            // 
            // txtBoxProductStock
            // 
            txtBoxProductStock.Location = new Point(6, 102);
            txtBoxProductStock.Name = "txtBoxProductStock";
            txtBoxProductStock.Size = new Size(100, 23);
            txtBoxProductStock.TabIndex = 2;
            // 
            // txtBoxProductName
            // 
            txtBoxProductName.Location = new Point(6, 46);
            txtBoxProductName.Name = "txtBoxProductName";
            txtBoxProductName.Size = new Size(100, 23);
            txtBoxProductName.TabIndex = 1;
            // 
            // btnProductadd
            // 
            btnProductadd.Location = new Point(6, 188);
            btnProductadd.Name = "btnProductadd";
            btnProductadd.Size = new Size(75, 23);
            btnProductadd.TabIndex = 0;
            btnProductadd.Text = "Ekle";
            btnProductadd.UseVisualStyleBackColor = true;
            btnProductadd.Click += btnProductadd_Click;
            // 
            // ShopOwnerPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1239, 471);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ShopOwnerPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rotalyz | Dükkan Sahibi Ekranı";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductList).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtBoxShopName;
        private Button btnShopCreate;
        private Label label2;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cmbShopSelect;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnProductUpdate;
        private TextBox txtBoxProductStock;
        private TextBox txtBoxProductName;
        private Button btnProductadd;
        private Button btnProductDelete;
        private Label label4;
        private TextBox txtBoxProductPrice;
        private Label label3;
        private Label label1;
        private DataGridView dgvProductList;
        private TextBox txtBoxCoordinate;
        private Label label5;
    }
}