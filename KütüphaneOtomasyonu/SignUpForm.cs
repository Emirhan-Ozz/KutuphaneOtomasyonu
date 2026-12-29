using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KütüphaneOtomasyonu
{
    public partial class SignUpForm : Form
    {
        SqlConnection con = new SqlConnection(Properties.Settings.Default.KütüphaneDBConnectionString);

        public SignUpForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ad = textBox1.Text.Trim();
            string sifre = maskedTextBox1.Text.Trim();

            if (ad == "" || sifre == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM Users WHERE user_name = @name", con);
                kontrol.Parameters.AddWithValue("@name", ad);
                if ((int)kontrol.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı alınmış, başka bir ad seçin.");
                    return;
                }

                SqlCommand com = new SqlCommand("INSERT INTO Users(user_name, user_password, is_admin) VALUES(@name, @password, 0)", con);
                com.Parameters.AddWithValue("@name", ad);
                com.Parameters.AddWithValue("@password", Sifre.Hashle(sifre));

                com.ExecuteNonQuery();

                MessageBox.Show("Kayıt başarılı!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
}
