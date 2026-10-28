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
            connectionStatus = new Label();
            label4 = new Label();
            shopNameBox = new TextBox();
            btnUpdateStatus = new Button();
            btnDeleteOrder = new Button();
            btnAddOrder = new Button();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            priorityBox = new ComboBox();
            deliveryAddressBox = new TextBox();
            customerNameBox = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            grpCourierDetails = new GroupBox();
            label20 = new Label();
            label21 = new Label();
            label19 = new Label();
            label22 = new Label();
            label13 = new Label();
            label23 = new Label();
            label15 = new Label();
            label24 = new Label();
            label14 = new Label();
            label25 = new Label();
            label18 = new Label();
            label26 = new Label();
            label17 = new Label();
            label16 = new Label();
            dgvCourier = new DataGridView();
            grpCourierOperations = new GroupBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            locationBox = new TextBox();
            cmbStatus = new ComboBox();
            cmbDriverType = new ComboBox();
            numberPlateBox = new TextBox();
            phoneNumberBox = new TextBox();
            nameSurnameBox = new TextBox();
            btnCourierDelete = new Button();
            btnCourierUpdate = new Button();
            btnCourierAdd = new Button();
            tabPage3 = new TabPage();
            groupBoxAssignmentAndRouteTransactionRecords = new GroupBox();
            groupBoxAvailableCouriers = new GroupBox();
            dgvAvailableCouriers = new DataGridView();
            groupBoxTransactions = new GroupBox();
            btnAssignAllAuto = new Button();
            btnManualAssign = new Button();
            groupBoxPendingOrders = new GroupBox();
            dgvPendingOrders = new DataGridView();
            tabPage4 = new TabPage();
            groupBoxNotifications = new GroupBox();
            label29 = new Label();
            label28 = new Label();
            label27 = new Label();
            dataGridView2 = new DataGridView();
            refreshBtn = new Button();
            cmbSituation = new ComboBox();
            cmbNotificationType = new ComboBox();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            grpCourierDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourier).BeginInit();
            grpCourierOperations.SuspendLayout();
            tabPage3.SuspendLayout();
            groupBoxAvailableCouriers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableCouriers).BeginInit();
            groupBoxTransactions.SuspendLayout();
            groupBoxPendingOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingOrders).BeginInit();
            tabPage4.SuspendLayout();
            groupBoxNotifications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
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
            tabControl1.Size = new Size(1011, 648);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(connectionStatus);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(shopNameBox);
            tabPage1.Controls.Add(btnUpdateStatus);
            tabPage1.Controls.Add(btnDeleteOrder);
            tabPage1.Controls.Add(btnAddOrder);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(priorityBox);
            tabPage1.Controls.Add(deliveryAddressBox);
            tabPage1.Controls.Add(customerNameBox);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1003, 620);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Siparişler";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // connectionStatus
            // 
            connectionStatus.AutoSize = true;
            connectionStatus.Location = new Point(888, 579);
            connectionStatus.Name = "connectionStatus";
            connectionStatus.Size = new Size(26, 15);
            connectionStatus.TabIndex = 16;
            connectionStatus.Text = "test";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(287, 165);
            label4.Name = "label4";
            label4.Size = new Size(72, 21);
            label4.TabIndex = 15;
            label4.Text = "Ürün Adı";
            // 
            // shopNameBox
            // 
            shopNameBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            shopNameBox.Location = new Point(287, 189);
            shopNameBox.Multiline = true;
            shopNameBox.Name = "shopNameBox";
            shopNameBox.PlaceholderText = "Ürün Adı Giriniz";
            shopNameBox.Size = new Size(216, 38);
            shopNameBox.TabIndex = 14;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(702, 256);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(113, 23);
            btnUpdateStatus.TabIndex = 13;
            btnUpdateStatus.Text = "Durum Güncelle";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.Location = new Point(621, 256);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(75, 23);
            btnDeleteOrder.TabIndex = 12;
            btnDeleteOrder.Text = "Siparişi Sil";
            btnDeleteOrder.UseVisualStyleBackColor = true;
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(540, 256);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(75, 23);
            btnAddOrder.TabIndex = 11;
            btnAddOrder.Text = "Sipariş Ekle";
            btnAddOrder.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(173, 285);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 231);
            dataGridView1.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(173, 267);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 9;
            label6.Text = "Sipariş Listesi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(530, 167);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 8;
            label5.Text = "Öncelik";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(530, 83);
            label3.Name = "label3";
            label3.Size = new Size(114, 21);
            label3.TabIndex = 6;
            label3.Text = "Teslimat Adresi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(287, 83);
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
            priorityBox.Location = new Point(530, 189);
            priorityBox.Name = "priorityBox";
            priorityBox.Size = new Size(216, 38);
            priorityBox.TabIndex = 4;
            // 
            // deliveryAddressBox
            // 
            deliveryAddressBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            deliveryAddressBox.Location = new Point(530, 107);
            deliveryAddressBox.Multiline = true;
            deliveryAddressBox.Name = "deliveryAddressBox";
            deliveryAddressBox.PlaceholderText = "Teslimat Adresi Giriniz";
            deliveryAddressBox.Size = new Size(216, 38);
            deliveryAddressBox.TabIndex = 2;
            // 
            // customerNameBox
            // 
            customerNameBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            customerNameBox.Location = new Point(287, 107);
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
            tabPage2.Controls.Add(grpCourierDetails);
            tabPage2.Controls.Add(dgvCourier);
            tabPage2.Controls.Add(grpCourierOperations);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1003, 620);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Kuryeler";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // grpCourierDetails
            // 
            grpCourierDetails.Controls.Add(label20);
            grpCourierDetails.Controls.Add(label21);
            grpCourierDetails.Controls.Add(label19);
            grpCourierDetails.Controls.Add(label22);
            grpCourierDetails.Controls.Add(label13);
            grpCourierDetails.Controls.Add(label23);
            grpCourierDetails.Controls.Add(label15);
            grpCourierDetails.Controls.Add(label24);
            grpCourierDetails.Controls.Add(label14);
            grpCourierDetails.Controls.Add(label25);
            grpCourierDetails.Controls.Add(label18);
            grpCourierDetails.Controls.Add(label26);
            grpCourierDetails.Controls.Add(label17);
            grpCourierDetails.Controls.Add(label16);
            grpCourierDetails.Location = new Point(12, 348);
            grpCourierDetails.Name = "grpCourierDetails";
            grpCourierDetails.Size = new Size(278, 266);
            grpCourierDetails.TabIndex = 2;
            grpCourierDetails.TabStop = false;
            grpCourierDetails.Text = "Seçili Kurye Detayı";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(152, 205);
            label20.Name = "label20";
            label20.Size = new Size(101, 15);
            label20.TabIndex = 27;
            label20.Text = "Aktif Sipariş Sayısı";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(152, 181);
            label21.Name = "label21";
            label21.Size = new Size(46, 15);
            label21.TabIndex = 26;
            label21.Text = "Konum";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(18, 205);
            label19.Name = "label19";
            label19.Size = new Size(101, 15);
            label19.TabIndex = 20;
            label19.Text = "Aktif Sipariş Sayısı";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(152, 121);
            label22.Name = "label22";
            label22.Size = new Size(67, 15);
            label22.TabIndex = 24;
            label22.Text = "Sürücü Tipi";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(18, 181);
            label13.Name = "label13";
            label13.Size = new Size(46, 15);
            label13.TabIndex = 19;
            label13.Text = "Konum";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(152, 150);
            label23.Name = "label23";
            label23.Size = new Size(44, 15);
            label23.TabIndex = 25;
            label23.Text = "Durum";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(18, 121);
            label15.Name = "label15";
            label15.Size = new Size(67, 15);
            label15.TabIndex = 17;
            label15.Text = "Sürücü Tipi";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(152, 39);
            label24.Name = "label24";
            label24.Size = new Size(57, 15);
            label24.TabIndex = 21;
            label24.Text = "Ad Soyad";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(18, 150);
            label14.Name = "label14";
            label14.Size = new Size(44, 15);
            label14.TabIndex = 18;
            label14.Text = "Durum";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(152, 64);
            label25.Name = "label25";
            label25.Size = new Size(46, 15);
            label25.TabIndex = 22;
            label25.Text = "Telefon";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(18, 39);
            label18.Name = "label18";
            label18.Size = new Size(57, 15);
            label18.TabIndex = 14;
            label18.Text = "Ad Soyad";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(152, 92);
            label26.Name = "label26";
            label26.Size = new Size(35, 15);
            label26.TabIndex = 23;
            label26.Text = "Plaka";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(18, 64);
            label17.Name = "label17";
            label17.Size = new Size(46, 15);
            label17.TabIndex = 15;
            label17.Text = "Telefon";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(18, 92);
            label16.Name = "label16";
            label16.Size = new Size(35, 15);
            label16.TabIndex = 16;
            label16.Text = "Plaka";
            // 
            // dgvCourier
            // 
            dgvCourier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourier.Location = new Point(307, 6);
            dgvCourier.Name = "dgvCourier";
            dgvCourier.Size = new Size(690, 608);
            dgvCourier.TabIndex = 1;
            // 
            // grpCourierOperations
            // 
            grpCourierOperations.Controls.Add(label12);
            grpCourierOperations.Controls.Add(label11);
            grpCourierOperations.Controls.Add(label10);
            grpCourierOperations.Controls.Add(label9);
            grpCourierOperations.Controls.Add(label8);
            grpCourierOperations.Controls.Add(label7);
            grpCourierOperations.Controls.Add(locationBox);
            grpCourierOperations.Controls.Add(cmbStatus);
            grpCourierOperations.Controls.Add(cmbDriverType);
            grpCourierOperations.Controls.Add(numberPlateBox);
            grpCourierOperations.Controls.Add(phoneNumberBox);
            grpCourierOperations.Controls.Add(nameSurnameBox);
            grpCourierOperations.Controls.Add(btnCourierDelete);
            grpCourierOperations.Controls.Add(btnCourierUpdate);
            grpCourierOperations.Controls.Add(btnCourierAdd);
            grpCourierOperations.Location = new Point(6, 6);
            grpCourierOperations.Name = "grpCourierOperations";
            grpCourierOperations.Size = new Size(284, 336);
            grpCourierOperations.TabIndex = 0;
            grpCourierOperations.TabStop = false;
            grpCourierOperations.Text = "Kurye İşlemleri";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(18, 241);
            label12.Name = "label12";
            label12.Size = new Size(46, 15);
            label12.TabIndex = 13;
            label12.Text = "Konum";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(18, 201);
            label11.Name = "label11";
            label11.Size = new Size(44, 15);
            label11.TabIndex = 12;
            label11.Text = "Durum";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(18, 155);
            label10.Name = "label10";
            label10.Size = new Size(67, 15);
            label10.TabIndex = 11;
            label10.Text = "Sürücü Tipi";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(18, 113);
            label9.Name = "label9";
            label9.Size = new Size(35, 15);
            label9.TabIndex = 10;
            label9.Text = "Plaka";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 72);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 9;
            label8.Text = "Telefon";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 30);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 1;
            label7.Text = "Ad Soyad";
            // 
            // locationBox
            // 
            locationBox.Location = new Point(140, 233);
            locationBox.Name = "locationBox";
            locationBox.Size = new Size(121, 23);
            locationBox.TabIndex = 8;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(140, 193);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 7;
            // 
            // cmbDriverType
            // 
            cmbDriverType.FormattingEnabled = true;
            cmbDriverType.Location = new Point(140, 147);
            cmbDriverType.Name = "cmbDriverType";
            cmbDriverType.Size = new Size(121, 23);
            cmbDriverType.TabIndex = 6;
            // 
            // numberPlateBox
            // 
            numberPlateBox.Location = new Point(140, 105);
            numberPlateBox.Name = "numberPlateBox";
            numberPlateBox.Size = new Size(121, 23);
            numberPlateBox.TabIndex = 5;
            // 
            // phoneNumberBox
            // 
            phoneNumberBox.Location = new Point(140, 64);
            phoneNumberBox.Name = "phoneNumberBox";
            phoneNumberBox.Size = new Size(121, 23);
            phoneNumberBox.TabIndex = 4;
            // 
            // nameSurnameBox
            // 
            nameSurnameBox.Location = new Point(140, 22);
            nameSurnameBox.Name = "nameSurnameBox";
            nameSurnameBox.Size = new Size(121, 23);
            nameSurnameBox.TabIndex = 3;
            // 
            // btnCourierDelete
            // 
            btnCourierDelete.Location = new Point(203, 292);
            btnCourierDelete.Name = "btnCourierDelete";
            btnCourierDelete.Size = new Size(75, 23);
            btnCourierDelete.TabIndex = 2;
            btnCourierDelete.Text = "Sil";
            btnCourierDelete.UseVisualStyleBackColor = true;
            // 
            // btnCourierUpdate
            // 
            btnCourierUpdate.Location = new Point(105, 292);
            btnCourierUpdate.Name = "btnCourierUpdate";
            btnCourierUpdate.Size = new Size(75, 23);
            btnCourierUpdate.TabIndex = 1;
            btnCourierUpdate.Text = "Güncelle";
            btnCourierUpdate.UseVisualStyleBackColor = true;
            // 
            // btnCourierAdd
            // 
            btnCourierAdd.Location = new Point(6, 292);
            btnCourierAdd.Name = "btnCourierAdd";
            btnCourierAdd.Size = new Size(75, 23);
            btnCourierAdd.TabIndex = 0;
            btnCourierAdd.Text = "Ekle";
            btnCourierAdd.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBoxAssignmentAndRouteTransactionRecords);
            tabPage3.Controls.Add(groupBoxAvailableCouriers);
            tabPage3.Controls.Add(groupBoxTransactions);
            tabPage3.Controls.Add(groupBoxPendingOrders);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1003, 620);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Atama ve Rota";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBoxAssignmentAndRouteTransactionRecords
            // 
            groupBoxAssignmentAndRouteTransactionRecords.Location = new Point(6, 421);
            groupBoxAssignmentAndRouteTransactionRecords.Name = "groupBoxAssignmentAndRouteTransactionRecords";
            groupBoxAssignmentAndRouteTransactionRecords.Size = new Size(991, 193);
            groupBoxAssignmentAndRouteTransactionRecords.TabIndex = 3;
            groupBoxAssignmentAndRouteTransactionRecords.TabStop = false;
            groupBoxAssignmentAndRouteTransactionRecords.Text = "Atama ve Rota İşlem Kayıtları";
            // 
            // groupBoxAvailableCouriers
            // 
            groupBoxAvailableCouriers.Controls.Add(dgvAvailableCouriers);
            groupBoxAvailableCouriers.Location = new Point(682, 6);
            groupBoxAvailableCouriers.Name = "groupBoxAvailableCouriers";
            groupBoxAvailableCouriers.Size = new Size(315, 409);
            groupBoxAvailableCouriers.TabIndex = 2;
            groupBoxAvailableCouriers.TabStop = false;
            groupBoxAvailableCouriers.Text = "Müsait Kuryeler";
            // 
            // dgvAvailableCouriers
            // 
            dgvAvailableCouriers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableCouriers.Location = new Point(6, 22);
            dgvAvailableCouriers.Name = "dgvAvailableCouriers";
            dgvAvailableCouriers.Size = new Size(303, 381);
            dgvAvailableCouriers.TabIndex = 0;
            // 
            // groupBoxTransactions
            // 
            groupBoxTransactions.Controls.Add(btnAssignAllAuto);
            groupBoxTransactions.Controls.Add(btnManualAssign);
            groupBoxTransactions.Location = new Point(368, 6);
            groupBoxTransactions.Name = "groupBoxTransactions";
            groupBoxTransactions.Size = new Size(250, 409);
            groupBoxTransactions.TabIndex = 1;
            groupBoxTransactions.TabStop = false;
            groupBoxTransactions.Text = "İşlemler";
            // 
            // btnAssignAllAuto
            // 
            btnAssignAllAuto.Location = new Point(37, 157);
            btnAssignAllAuto.Name = "btnAssignAllAuto";
            btnAssignAllAuto.Size = new Size(176, 61);
            btnAssignAllAuto.TabIndex = 1;
            btnAssignAllAuto.Text = "Tümünü Otomatik Ata >>";
            btnAssignAllAuto.UseVisualStyleBackColor = true;
            // 
            // btnManualAssign
            // 
            btnManualAssign.ImageAlign = ContentAlignment.BottomCenter;
            btnManualAssign.Location = new Point(37, 90);
            btnManualAssign.Name = "btnManualAssign";
            btnManualAssign.Size = new Size(176, 61);
            btnManualAssign.TabIndex = 0;
            btnManualAssign.Text = "Manuel Ata >>";
            btnManualAssign.UseVisualStyleBackColor = true;
            // 
            // groupBoxPendingOrders
            // 
            groupBoxPendingOrders.Controls.Add(dgvPendingOrders);
            groupBoxPendingOrders.Location = new Point(6, 6);
            groupBoxPendingOrders.Name = "groupBoxPendingOrders";
            groupBoxPendingOrders.Size = new Size(315, 409);
            groupBoxPendingOrders.TabIndex = 0;
            groupBoxPendingOrders.TabStop = false;
            groupBoxPendingOrders.Text = "Bekleyen Siparişler";
            // 
            // dgvPendingOrders
            // 
            dgvPendingOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingOrders.Location = new Point(6, 22);
            dgvPendingOrders.Name = "dgvPendingOrders";
            dgvPendingOrders.Size = new Size(303, 381);
            dgvPendingOrders.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(groupBoxNotifications);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1003, 620);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Bildirimler";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBoxNotifications
            // 
            groupBoxNotifications.Controls.Add(label29);
            groupBoxNotifications.Controls.Add(label28);
            groupBoxNotifications.Controls.Add(label27);
            groupBoxNotifications.Controls.Add(dataGridView2);
            groupBoxNotifications.Controls.Add(refreshBtn);
            groupBoxNotifications.Controls.Add(cmbSituation);
            groupBoxNotifications.Controls.Add(cmbNotificationType);
            groupBoxNotifications.Controls.Add(dateTimePicker2);
            groupBoxNotifications.Controls.Add(dateTimePicker1);
            groupBoxNotifications.Location = new Point(6, 3);
            groupBoxNotifications.Name = "groupBoxNotifications";
            groupBoxNotifications.Size = new Size(991, 613);
            groupBoxNotifications.TabIndex = 0;
            groupBoxNotifications.TabStop = false;
            groupBoxNotifications.Text = "Bildirimler";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(439, 32);
            label29.Name = "label29";
            label29.Size = new Size(44, 15);
            label29.TabIndex = 8;
            label29.Text = "Durum";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(292, 32);
            label28.Name = "label28";
            label28.Size = new Size(76, 15);
            label28.TabIndex = 7;
            label28.Text = "Bildirim Türü";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(7, 32);
            label27.Name = "label27";
            label27.Size = new Size(70, 15);
            label27.TabIndex = 6;
            label27.Text = "Tarih Aralığı";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(6, 107);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(979, 489);
            dataGridView2.TabIndex = 5;
            // 
            // refreshBtn
            // 
            refreshBtn.Location = new Point(594, 58);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(75, 23);
            refreshBtn.TabIndex = 4;
            refreshBtn.Text = "Yenile";
            refreshBtn.UseVisualStyleBackColor = true;
            // 
            // cmbSituation
            // 
            cmbSituation.FormattingEnabled = true;
            cmbSituation.Location = new Point(439, 59);
            cmbSituation.Name = "cmbSituation";
            cmbSituation.Size = new Size(121, 23);
            cmbSituation.TabIndex = 3;
            // 
            // cmbNotificationType
            // 
            cmbNotificationType.FormattingEnabled = true;
            cmbNotificationType.Location = new Point(292, 59);
            cmbNotificationType.Name = "cmbNotificationType";
            cmbNotificationType.Size = new Size(121, 23);
            cmbNotificationType.TabIndex = 2;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(137, 59);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(112, 23);
            dateTimePicker2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(7, 59);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(112, 23);
            dateTimePicker1.TabIndex = 0;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1035, 664);
            Controls.Add(tabControl1);
            Name = "HomePage";
            Text = "HomePage";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            grpCourierDetails.ResumeLayout(false);
            grpCourierDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourier).EndInit();
            grpCourierOperations.ResumeLayout(false);
            grpCourierOperations.PerformLayout();
            tabPage3.ResumeLayout(false);
            groupBoxAvailableCouriers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAvailableCouriers).EndInit();
            groupBoxTransactions.ResumeLayout(false);
            groupBoxPendingOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPendingOrders).EndInit();
            tabPage4.ResumeLayout(false);
            groupBoxNotifications.ResumeLayout(false);
            groupBoxNotifications.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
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
        private Label label3;
        private Label label2;
        private ComboBox priorityBox;
        private Button btnUpdateStatus;
        private Button btnDeleteOrder;
        private Button btnAddOrder;
        private DataGridView dataGridView1;
        private Label label6;
        private GroupBox grpCourierOperations;
        private Button btnCourierDelete;
        private Button btnCourierUpdate;
        private Button btnCourierAdd;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox locationBox;
        private ComboBox cmbStatus;
        private ComboBox cmbDriverType;
        private TextBox numberPlateBox;
        private TextBox phoneNumberBox;
        private TextBox nameSurnameBox;
        private DataGridView dgvCourier;
        private GroupBox grpCourierDetails;
        private Label label13;
        private Label label15;
        private Label label14;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label20;
        private Label label21;
        private Label label19;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private GroupBox groupBoxTransactions;
        private GroupBox groupBoxPendingOrders;
        private GroupBox groupBoxAvailableCouriers;
        private DataGridView dgvAvailableCouriers;
        private Button btnAssignAllAuto;
        private Button btnManualAssign;
        private DataGridView dgvPendingOrders;
        private GroupBox groupBoxAssignmentAndRouteTransactionRecords;
        private GroupBox groupBoxNotifications;
        private Button refreshBtn;
        private ComboBox comboBox2;
        private ComboBox cmbNotificationType;
        private ComboBox cmbSituation;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private DataGridView dataGridView2;
        private Label label29;
        private Label label28;
        private Label label27;
        private Label label4;
        private TextBox shopNameBox;
        private Label connectionStatus;
    }
}