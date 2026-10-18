namespace rotalyz
{
    partial class HomePage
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            updateStatusButton = new Button();
            deleteOrder = new Button();
            addOrderButton = new Button();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            priorityBox = new ComboBox();
            distanceBox = new TextBox();
            deliveryAddressBox = new TextBox();
            customerNameBox = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(703, 509);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(updateStatusButton);
            tabPage1.Controls.Add(deleteOrder);
            tabPage1.Controls.Add(addOrderButton);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(priorityBox);
            tabPage1.Controls.Add(distanceBox);
            tabPage1.Controls.Add(deliveryAddressBox);
            tabPage1.Controls.Add(customerNameBox);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(695, 481);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Siparişler";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // updateStatusButton
            // 
            updateStatusButton.Location = new Point(552, 213);
            updateStatusButton.Name = "updateStatusButton";
            updateStatusButton.Size = new Size(113, 23);
            updateStatusButton.TabIndex = 13;
            updateStatusButton.Text = "Durum Güncelle";
            updateStatusButton.UseVisualStyleBackColor = true;
            // 
            // deleteOrder
            // 
            deleteOrder.Location = new Point(471, 213);
            deleteOrder.Name = "deleteOrder";
            deleteOrder.Size = new Size(75, 23);
            deleteOrder.TabIndex = 12;
            deleteOrder.Text = "Siparişi Sil";
            deleteOrder.UseVisualStyleBackColor = true;
            // 
            // addOrderButton
            // 
            addOrderButton.Location = new Point(390, 213);
            addOrderButton.Name = "addOrderButton";
            addOrderButton.Size = new Size(75, 23);
            addOrderButton.TabIndex = 11;
            addOrderButton.Text = "Sipariş Ekle";
            addOrderButton.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 242);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 231);
            dataGridView1.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 224);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 9;
            label6.Text = "Sipariş Listesi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(390, 123);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 8;
            label5.Text = "Öncelik";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 123);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 7;
            label4.Text = "Mesafe (km)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(390, 39);
            label3.Name = "label3";
            label3.Size = new Size(114, 21);
            label3.TabIndex = 6;
            label3.Text = "Teslimat Adresi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(95, 39);
            label2.Name = "label2";
            label2.Size = new Size(90, 21);
            label2.TabIndex = 5;
            label2.Text = "Müşteri Adı";
            // 
            // priorityBox
            // 
            priorityBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            priorityBox.FormattingEnabled = true;
            priorityBox.Items.AddRange(new object[] { "Yavaş", "Normal", "Acil" });
            priorityBox.Location = new Point(390, 145);
            priorityBox.Name = "priorityBox";
            priorityBox.Size = new Size(216, 38);
            priorityBox.TabIndex = 4;
            // 
            // distanceBox
            // 
            distanceBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            distanceBox.Location = new Point(95, 145);
            distanceBox.Multiline = true;
            distanceBox.Name = "distanceBox";
            distanceBox.PlaceholderText = "Örn. 5";
            distanceBox.Size = new Size(216, 38);
            distanceBox.TabIndex = 3;
            // 
            // deliveryAddressBox
            // 
            deliveryAddressBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            deliveryAddressBox.Location = new Point(390, 63);
            deliveryAddressBox.Multiline = true;
            deliveryAddressBox.Name = "deliveryAddressBox";
            deliveryAddressBox.PlaceholderText = "Teslimat Adresi Giriniz";
            deliveryAddressBox.Size = new Size(216, 38);
            deliveryAddressBox.TabIndex = 2;
            // 
            // customerNameBox
            // 
            customerNameBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            customerNameBox.Location = new Point(95, 63);
            customerNameBox.Multiline = true;
            customerNameBox.Name = "customerNameBox";
            customerNameBox.PlaceholderText = "Müşteri Adı Giriniz";
            customerNameBox.Size = new Size(216, 38);
            customerNameBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(6, 3);
            label1.Name = "label1";
            label1.Size = new Size(124, 19);
            label1.TabIndex = 0;
            label1.Text = "Sipariş Yönetimi";
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(695, 398);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Kuryeler";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(695, 398);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Atama ve Rota";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(695, 398);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Bildirimler";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(727, 533);
            Controls.Add(tabControl1);
            Name = "HomePage";
            Text = "HomePage";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label1;
        private TextBox distanceBox;
        private TextBox deliveryAddressBox;
        private TextBox customerNameBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox priorityBox;
        private Button updateStatusButton;
        private Button deleteOrder;
        private Button addOrderButton;
        private DataGridView dataGridView1;
        private Label label6;
    }
}