namespace rotalyz
{
    partial class FrmRegister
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
            nameBox = new TextBox();
            surnameBox = new TextBox();
            emailBox = new TextBox();
            pswrdBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbRole = new ComboBox();
            userBindingSource = new BindingSource(components);
            btnRegister = new Button();
            label5 = new Label();
            btnLogin = new Button();
            label6 = new Label();
            label7 = new Label();
            loginPswrdBox = new TextBox();
            loginEmailBox = new TextBox();
            txtBoxCoordinate = new TextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).BeginInit();
            SuspendLayout();
            // 
            // nameBox
            // 
            nameBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            nameBox.Location = new Point(127, 80);
            nameBox.Multiline = true;
            nameBox.Name = "nameBox";
            nameBox.PlaceholderText = "İsim Giriniz";
            nameBox.Size = new Size(216, 38);
            nameBox.TabIndex = 2;
            // 
            // surnameBox
            // 
            surnameBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            surnameBox.Location = new Point(127, 124);
            surnameBox.Multiline = true;
            surnameBox.Name = "surnameBox";
            surnameBox.PlaceholderText = "Soyisim Giriniz";
            surnameBox.Size = new Size(216, 38);
            surnameBox.TabIndex = 3;
            // 
            // emailBox
            // 
            emailBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            emailBox.Location = new Point(127, 168);
            emailBox.Multiline = true;
            emailBox.Name = "emailBox";
            emailBox.PlaceholderText = "E-posta Giriniz";
            emailBox.Size = new Size(216, 38);
            emailBox.TabIndex = 4;
            // 
            // pswrdBox
            // 
            pswrdBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            pswrdBox.Location = new Point(127, 212);
            pswrdBox.Multiline = true;
            pswrdBox.Name = "pswrdBox";
            pswrdBox.PlaceholderText = "Şifre Giriniz";
            pswrdBox.Size = new Size(216, 38);
            pswrdBox.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(42, 134);
            label2.Name = "label2";
            label2.Size = new Size(65, 21);
            label2.TabIndex = 6;
            label2.Text = "Soyisim";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(65, 90);
            label1.Name = "label1";
            label1.Size = new Size(39, 21);
            label1.TabIndex = 7;
            label1.Text = "İsim";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(51, 178);
            label3.Name = "label3";
            label3.Size = new Size(62, 21);
            label3.TabIndex = 8;
            label3.Text = "E-posta";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(54, 222);
            label4.Name = "label4";
            label4.Size = new Size(53, 21);
            label4.TabIndex = 9;
            label4.Text = "Parola";
            // 
            // cmbRole
            // 
            cmbRole.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(127, 256);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(216, 38);
            cmbRole.TabIndex = 10;
            // 
            // userBindingSource
            // 
            userBindingSource.DataSource = typeof(Model.Entity.User);
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(127, 348);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.Location = new Point(71, 266);
            label5.Name = "label5";
            label5.Size = new Size(33, 21);
            label5.TabIndex = 13;
            label5.Text = "Rol";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(544, 249);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 14;
            btnLogin.Text = "Giriş Yap";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.Location = new Point(412, 215);
            label6.Name = "label6";
            label6.Size = new Size(53, 21);
            label6.TabIndex = 18;
            label6.Text = "Parola";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label7.Location = new Point(409, 171);
            label7.Name = "label7";
            label7.Size = new Size(62, 21);
            label7.TabIndex = 17;
            label7.Text = "E-posta";
            // 
            // loginPswrdBox
            // 
            loginPswrdBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            loginPswrdBox.Location = new Point(485, 205);
            loginPswrdBox.Multiline = true;
            loginPswrdBox.Name = "loginPswrdBox";
            loginPswrdBox.PlaceholderText = "Şifre Giriniz";
            loginPswrdBox.Size = new Size(216, 38);
            loginPswrdBox.TabIndex = 16;
            // 
            // loginEmailBox
            // 
            loginEmailBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            loginEmailBox.Location = new Point(485, 161);
            loginEmailBox.Multiline = true;
            loginEmailBox.Name = "loginEmailBox";
            loginEmailBox.PlaceholderText = "E-posta Giriniz";
            loginEmailBox.Size = new Size(216, 38);
            loginEmailBox.TabIndex = 15;
            // 
            // txtBoxCoordinate
            // 
            txtBoxCoordinate.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtBoxCoordinate.Location = new Point(127, 304);
            txtBoxCoordinate.Multiline = true;
            txtBoxCoordinate.Name = "txtBoxCoordinate";
            txtBoxCoordinate.PlaceholderText = "39.92, 32.83";
            txtBoxCoordinate.Size = new Size(216, 38);
            txtBoxCoordinate.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label8.Location = new Point(52, 314);
            label8.Name = "label8";
            label8.Size = new Size(69, 21);
            label8.TabIndex = 20;
            label8.Text = "Kordinat";
            // 
            // FrmRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label8);
            Controls.Add(txtBoxCoordinate);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(loginPswrdBox);
            Controls.Add(loginEmailBox);
            Controls.Add(btnLogin);
            Controls.Add(label5);
            Controls.Add(btnRegister);
            Controls.Add(cmbRole);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pswrdBox);
            Controls.Add(emailBox);
            Controls.Add(surnameBox);
            Controls.Add(nameBox);
            Name = "FrmRegister";
            Text = "Kayıt OL";
            ((System.ComponentModel.ISupportInitialize)userBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox nameBox;
        private TextBox surnameBox;
        private TextBox emailBox;
        private TextBox pswrdBox;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private ComboBox cmbRole;
        private BindingSource userBindingSource;
        private Button btnRegister;
        private Label label5;
        private Button btnLogin;
        private Label label6;
        private Label label7;
        private TextBox loginPswrdBox;
        private TextBox loginEmailBox;
        private TextBox txtBoxCoordinate;
        private Label label8;
    }
}