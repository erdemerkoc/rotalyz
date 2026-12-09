namespace rotalyz
{
    partial class CourierPage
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CourierPage));
            groupBox1 = new GroupBox();
            btnAcceptOrder = new Button();
            dgvOrders = new DataGridView();
            label1 = new Label();
            txtCoordinate = new TextBox();
            btnSaveCoordinate = new Button();
            groupBox2 = new GroupBox();
            btnOrderCancelled = new Button();
            orderDelivered = new Button();
            dgvAssignedOrder = new DataGridView();
            bindingSource1 = new BindingSource(components);
            groupBox3 = new GroupBox();
            dgvDeliveredOrder = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignedOrder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeliveredOrder).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAcceptOrder);
            groupBox1.Controls.Add(dgvOrders);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtCoordinate);
            groupBox1.Controls.Add(btnSaveCoordinate);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(485, 577);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Verilen Siparişler";
            // 
            // btnAcceptOrder
            // 
            btnAcceptOrder.Location = new Point(6, 537);
            btnAcceptOrder.Name = "btnAcceptOrder";
            btnAcceptOrder.Size = new Size(107, 34);
            btnAcceptOrder.TabIndex = 5;
            btnAcceptOrder.Text = "Siparişi Kabul Et";
            btnAcceptOrder.UseVisualStyleBackColor = true;
            btnAcceptOrder.Click += btnAcceptOrder_Click;
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(6, 54);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.Size = new Size(473, 474);
            dgvOrders.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 28);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 3;
            label1.Text = "Koordinat";
            // 
            // txtCoordinate
            // 
            txtCoordinate.Location = new Point(80, 25);
            txtCoordinate.Name = "txtCoordinate";
            txtCoordinate.Size = new Size(205, 23);
            txtCoordinate.TabIndex = 1;
            // 
            // btnSaveCoordinate
            // 
            btnSaveCoordinate.Location = new Point(314, 28);
            btnSaveCoordinate.Name = "btnSaveCoordinate";
            btnSaveCoordinate.Size = new Size(75, 23);
            btnSaveCoordinate.TabIndex = 0;
            btnSaveCoordinate.Text = "Kaydet";
            btnSaveCoordinate.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnOrderCancelled);
            groupBox2.Controls.Add(orderDelivered);
            groupBox2.Controls.Add(dgvAssignedOrder);
            groupBox2.Location = new Point(503, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(485, 577);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Alınan Siparişler";
            // 
            // btnOrderCancelled
            // 
            btnOrderCancelled.Location = new Point(336, 534);
            btnOrderCancelled.Name = "btnOrderCancelled";
            btnOrderCancelled.Size = new Size(143, 34);
            btnOrderCancelled.TabIndex = 7;
            btnOrderCancelled.Text = "Siparişi İptal Et";
            btnOrderCancelled.UseVisualStyleBackColor = true;
            btnOrderCancelled.Click += btnOrderCancelled_Click;
            // 
            // orderDelivered
            // 
            orderDelivered.Location = new Point(6, 534);
            orderDelivered.Name = "orderDelivered";
            orderDelivered.Size = new Size(143, 34);
            orderDelivered.TabIndex = 6;
            orderDelivered.Text = "Siparişi Teslim Edildi";
            orderDelivered.UseVisualStyleBackColor = true;
            orderDelivered.Click += orderDelivered_Click;
            // 
            // dgvAssignedOrder
            // 
            dgvAssignedOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignedOrder.Location = new Point(6, 22);
            dgvAssignedOrder.Name = "dgvAssignedOrder";
            dgvAssignedOrder.Size = new Size(473, 506);
            dgvAssignedOrder.TabIndex = 0;
            dgvAssignedOrder.CellClick += dgvAssignedOrder_CellClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvDeliveredOrder);
            groupBox3.Location = new Point(994, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(485, 577);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Teslim Edilen Siparişler";
            // 
            // dgvDeliveredOrder
            // 
            dgvDeliveredOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeliveredOrder.Location = new Point(6, 22);
            dgvDeliveredOrder.Name = "dgvDeliveredOrder";
            dgvDeliveredOrder.Size = new Size(468, 549);
            dgvDeliveredOrder.TabIndex = 0;
            // 
            // CourierPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1480, 600);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CourierPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rotalyz | Kurye Ekranı";
            Load += CourierPage_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAssignedOrder).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeliveredOrder).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvOrders;
        private Label label1;
        private TextBox txtCoordinate;
        private Button btnSaveCoordinate;
        private Button btnAcceptOrder;
        private GroupBox groupBox2;
        private Button orderDelivered;
        private DataGridView dgvAssignedOrder;
        private BindingSource bindingSource1;
        private Button btnOrderCancelled;
        private GroupBox groupBox3;
        private DataGridView dgvDeliveredOrder;
    }
}