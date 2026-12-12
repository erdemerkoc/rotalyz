using Microsoft.EntityFrameworkCore;
using rotalyz.Helpers;
using rotalyz.Model.Entity;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace rotalyz
{
    public partial class FrmRegister : Form

    {
        private readonly AppDbContext _context;

        public FrmRegister(AppDbContext context)
        {
            InitializeComponent();

            cmbRole.DataSource = Enum.GetValues(typeof(UserRole)).Cast<UserRole>().Select(r => r.ToFriendlyString()).ToArray();
            _context = context;


        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string coordinateText = txtBoxCoordinate.Text.Trim();

            if (string.IsNullOrWhiteSpace(nameBox.Text) ||
                string.IsNullOrWhiteSpace(surnameBox.Text) ||
                string.IsNullOrWhiteSpace(emailBox.Text) ||
                string.IsNullOrWhiteSpace(pswrdBox.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            try
            {
                string email = emailBox.Text.Trim();

                bool emailExists = await _context.Users.AnyAsync(u => u.Email == email);

                if (emailExists)
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                    return;
                }

                if (!CoordinateHelper.TryParseOrShowWarning(coordinateText, out double latitude, out double longitude))
                    return;

                var user = new User
                {
                    Name = nameBox.Text.Trim(),
                    Surname = surnameBox.Text.Trim(),
                    Email = email,
                    Latitude = latitude,
                    Longitude = longitude,
                    PasswordHash = PasswordHelper.HashPassword(pswrdBox.Text),

                    Role = (UserRole)cmbRole.SelectedIndex + 1
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                MessageBox.Show("Kullanıcı başarıyla kaydedildi.");

                nameBox.Clear();
                surnameBox.Clear();
                emailBox.Clear();
                pswrdBox.Clear();
                cmbRole.SelectedIndex = 0;
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Kullanıcı kaydedilemedi. Veritabanı bilgilerini kontrol edin.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email, password;

            email = loginEmailBox.Text.Trim();
            password = loginPswrdBox.Text.Trim();

            var user = _context.Users
                .FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                MessageBox.Show("Kullanıcı bulunamadı.");
                return;
            }
            
            if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                MessageBox.Show("Parola hatalı.");
                return;
            }

            Form? targetForm = null;

            switch (user.Role)
            {
                case UserRole.Customer:
                      targetForm = new CustomerPage(_context, user);
                    break;

                case UserRole.Courier:
                      targetForm = new CourierPage(_context, user);
                    break;

                case UserRole.ShopOwner:
                    targetForm = new ShopOwnerPage(_context, user.Id);
                   
                    break;

                default:
                    MessageBox.Show("Kullanıcı rolü geçersiz.");
                    return;
            }

            if(targetForm == null)
            {
                MessageBox.Show("Hedef form oluşturulamadı.");
                return;
            }

            targetForm.FormClosed += (s, args) => this.Show();


            //go related form 

            targetForm.Show();
            this.Hide();
        }

    }
    }

