using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace KütüphaneOtomasyonu
{
    public partial class AdminMainForm : Form
    {
        SqlConnection con = new SqlConnection(Properties.Settings.Default.KütüphaneDBConnectionString);

        public AdminMainForm()
        {
            InitializeComponent();
            label1.Text = "Hoş geldiniz " + AppState.userName + "!";

            textBox2.KeyPress += textBox2_KeyPress;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // Maskedeki ayraç gibi buradaki "/" de bilgisayarın dil ayarına uyar.
        private const string TarihBicimi = "dd/MM/yyyy";

        private bool TarihOku(out DateTime tarih)
        {
            return DateTime.TryParseExact(maskedTextBox1.Text, TarihBicimi, CultureInfo.CurrentCulture, DateTimeStyles.None, out tarih);
        }

        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Books", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            if (!TarihOku(out DateTime yayinTarihi))
            {
                MessageBox.Show("Yayın tarihini gün/ay/yıl olarak girin, örneğin 01.01.1949.");
                return;
            }

            try
            {
                con.Open();

                SqlCommand com = new SqlCommand("INSERT INTO Books(book_name, publish_year, author) VALUES(@name, @year, @author)", con);
                com.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                com.Parameters.Add("@year", SqlDbType.Date).Value = yayinTarihi;
                com.Parameters.AddWithValue("@author", textBox2.Text.Trim());

                com.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                Listele();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek kitabı seçin!");
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                con.Open();

                SqlCommand com = new SqlCommand("DELETE FROM Books WHERE book_id = @id", con);
                com.Parameters.AddWithValue("@id", bookId);

                com.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                Listele();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek kitabı seçin!");
                return;
            }

            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            if (!TarihOku(out DateTime yayinTarihi))
            {
                MessageBox.Show("Yayın tarihini gün/ay/yıl olarak girin, örneğin 01.01.1949.");
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                con.Open();

                SqlCommand com = new SqlCommand("UPDATE Books SET book_name = @name, publish_year = @year, author = @author WHERE book_id = @id", con);
                com.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                com.Parameters.Add("@year", SqlDbType.Date).Value = yayinTarihi;
                com.Parameters.AddWithValue("@author", textBox2.Text.Trim());
                com.Parameters.AddWithValue("@id", bookId);

                com.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                Listele();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem != null)
            {
                DataRowView kitap = (DataRowView)dataGridView1.Rows[e.RowIndex].DataBoundItem;
                textBox1.Text = kitap["book_name"].ToString();
                maskedTextBox1.Text = ((DateTime)kitap["publish_year"]).ToString(TarihBicimi);
                textBox2.Text = kitap["author"].ToString();
            }
        }

        private void maskedTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Çıkış yapmak istiyor musunuz?",
                "Çıkış",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}