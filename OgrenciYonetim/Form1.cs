using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OgrenciYonetim
{
    public partial class Form1 : Form
    {
        
        SqlConnection baglanti = new SqlConnection(
            @"Server=(localdb)\MSSQLLocalDB;Database=OgrenciDB;Trusted_Connection=True;");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        
        void Listele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Ogrenciler (Ad, Soyad, Yas) VALUES (@ad, @soyad, @yas)", baglanti);
                komut.Parameters.AddWithValue("@ad", txtAd.Text);
                komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                komut.Parameters.AddWithValue("@yas", Convert.ToInt32(txtYas.Text));
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Öğrenci eklendi!");
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
                baglanti.Close();
            }
        }

        
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("DELETE FROM Ogrenciler WHERE Id=@id", baglanti);
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    MessageBox.Show("Kayıt silindi!");
                    Listele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
                baglanti.Close();
            }
        }

        
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(
                        "UPDATE Ogrenciler SET Ad=@ad, Soyad=@soyad, Yas=@yas WHERE Id=@id", baglanti);
                    komut.Parameters.AddWithValue("@ad", txtAd.Text);
                    komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    komut.Parameters.AddWithValue("@yas", Convert.ToInt32(txtYas.Text));
                    komut.Parameters.AddWithValue("@id", id);
                    komut.ExecuteNonQuery();
                    baglanti.Close();
                    MessageBox.Show("Kayıt güncellendi!");
                    Listele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
                baglanti.Close();
            }
        }

        
        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells["Ad"].Value.ToString();
                txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells["Soyad"].Value.ToString();
                txtYas.Text = dataGridView1.Rows[e.RowIndex].Cells["Yas"].Value.ToString();
            }
        }
    }
}
