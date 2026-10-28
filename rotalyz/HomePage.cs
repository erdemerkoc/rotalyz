
using System;
using System.Drawing;
using System.Windows.Forms;

namespace rotalyz
{
    public partial class HomePage : Form
    {
        private bool isConnected = false;

        public HomePage()
        {
            InitializeComponent();
            this.Load += HomePage_Load;
        }

        private void HomePage_Load(object? sender, EventArgs e)
        {
            ConnectDb();
            
        }

        private void ConnectDb()
        {
            try
            {
                using (var connection = Data.DbConnection.GetConnection())
                {
                    connection.Open();
                    isConnected = true;
                }
            }
            catch (Exception ex)
            {
                isConnected = false;

                MessageBox.Show(
                    $"Database connection failed: {ex.Message}",
                    "Connection Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            if (isConnected)
            {
                connectionStatus.Text = "Bağlandı";
                connectionStatus.ForeColor = Color.Green;
            }
            else
            {
                connectionStatus.Text = "Bağlantı Hatası";
                connectionStatus.ForeColor = Color.Red;
            }
        }
    }
}
