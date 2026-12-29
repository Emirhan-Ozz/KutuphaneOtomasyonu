using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KütüphaneOtomasyonu
{
    public partial class LoginForm : Form
    {
        SqlConnection con = new SqlConnection(Properties.Settings.Default.KütüphaneDBConnectionString);

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form ExistingForm = Application.OpenForms["SignUpForm"];

            if (ExistingForm != null)
            {
                ExistingForm.Focus();
                ExistingForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                SignUpForm signUpForm = new SignUpForm();
                signUpForm.Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text.Trim() == "" || maskedTextBox2.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!");
                return;
            }

            try
            {
                con.Open();

                if (GirisYap(maskedTextBox1.Text.Trim(), maskedTextBox2.Text.Trim()))
                {
                    Form frm = AppState.isAdmin ? (Form)new AdminMainForm() : new UserMainForm();
                    frm.FormClosed += AnaForm_FormClosed;
                    maskedTextBox2.Clear();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Giriş Yaptınız!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private bool GirisYap(string ad, string sifre)
        {
            SqlCommand com = new SqlCommand("SELECT user_id, user_name, user_password, is_admin FROM Users WHERE user_name = @name", con);
            com.Parameters.AddWithValue("@name", ad);

            string kayit = null;
            using (SqlDataReader dr = com.ExecuteReader())
            {
                while (dr.Read())
                {
                    if (Sifre.Dogrula(sifre, dr.GetString(2)))
                    {
                        AppState.userID = dr.GetInt32(0);
                        AppState.userName = dr.GetString(1);
                        AppState.isAdmin = dr.GetBoolean(3);
                        kayit = dr.GetString(2);
                        break;
                    }
                }
            }

            if (kayit == null)
            {
                return false;
            }

            if (!Sifre.HashliMi(kayit))
            {
                SqlCommand guncelle = new SqlCommand("UPDATE Users SET user_password = @password WHERE user_id = @id", con);
                guncelle.Parameters.AddWithValue("@password", Sifre.Hashle(sifre));
                guncelle.Parameters.AddWithValue("@id", AppState.userID);
                guncelle.ExecuteNonQuery();
            }

            return true;
        }

        // Ana ekran kapanınca giriş ekranına dönülür, program arkada açık kalmaz.
        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            AppState.userID = null;
            AppState.userName = null;
            AppState.isAdmin = false;

            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.Show();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}