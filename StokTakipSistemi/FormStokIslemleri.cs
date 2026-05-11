using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace StokTakipSistemi
{
    public partial class FormStokIslemleri : Form
    {
        string baglantiCumlesi =
@"Server=DESKTOP-LTD6V1K\SQLEXPRESS;
Database=StokTakipDB;
Trusted_Connection=True;
TrustServerCertificate=True;";

        public FormStokIslemleri()
        {
            InitializeComponent();
        }

        private void FormStokIslemleri_Load(object sender, EventArgs e)
        {
            

            UrunleriGetir();
            StokHareketleriniListele();

            dgvHareketGecmisi.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            dgvHareketGecmisi.Columns["Miktar"].HeaderText = "Miktar";
            dgvHareketGecmisi.Columns["HareketTuru"].HeaderText = "Hareket Türü";
            dgvHareketGecmisi.Columns["Tarih"].HeaderText = "İşlem Tarihi";
            dgvHareketGecmisi.Columns["Aciklama"].HeaderText = "Açıklama";
        }

        void UrunleriGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT UrunId, UrunAdi FROM Urunler", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUrun.DataSource = dt;
                cmbUrun.DisplayMember = "UrunAdi";
                cmbUrun.ValueMember = "UrunId";
                cmbUrun.SelectedIndex = -1;
            }
        }

        void StokHareketleriniListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT 
                SH.HareketId,
                U.UrunAdi,
                SH.HareketTuru,
                SH.Miktar,
                SH.Tarih,
                SH.Aciklama
              FROM StokHareketleri SH
              INNER JOIN Urunler U ON U.UrunId = SH.UrunId
              ORDER BY SH.Tarih DESC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHareketGecmisi.DataSource = dt;


                dgvHareketGecmisi.Columns["HareketId"].Visible = false;
                dgvHareketGecmisi.Columns["UrunAdi"].Width = 120;
                dgvHareketGecmisi.Columns["HareketTuru"].Width = 90;
                dgvHareketGecmisi.Columns["Miktar"].Width = 70;
                dgvHareketGecmisi.Columns["Tarih"].Width = 150;
                dgvHareketGecmisi.Columns["Aciklama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            
            if (cmbUrun.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            
            if (!rbGiris.Checked && !rbCikis.Checked)
            {
                MessageBox.Show("Lütfen işlem türünü seçiniz.");
                return;
            }

            
            if (!int.TryParse(txtMiktar.Text, out int islemMiktari) || islemMiktari <= 0)
            {
                MessageBox.Show("Geçerli bir miktar giriniz.");
                return;
            }

            string hareketTuru = rbGiris.Checked ? "GIRIS" : "CIKIS";
            int urunId = Convert.ToInt32(cmbUrun.SelectedValue);

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();

                
                SqlCommand stokOku = new SqlCommand(
                    "SELECT Miktar FROM Urunler WHERE UrunId = @id", baglanti);
                stokOku.Parameters.AddWithValue("@id", urunId);

                object sonuc = stokOku.ExecuteScalar();
                if (sonuc == null)
                {
                    MessageBox.Show("Ürün bulunamadı.");
                    return;
                }

                int mevcutStok = Convert.ToInt32(sonuc);

                
                if (hareketTuru == "CIKIS" && mevcutStok < islemMiktari)
                {
                    MessageBox.Show("Stok yetersiz.");
                    return;
                }

                int yeniStok = hareketTuru == "GIRIS"
                    ? mevcutStok + islemMiktari
                    : mevcutStok - islemMiktari;

                
                SqlCommand stokGuncelle = new SqlCommand(
                    "UPDATE Urunler SET Miktar = @miktar WHERE UrunId = @id", baglanti);
                stokGuncelle.Parameters.AddWithValue("@miktar", yeniStok);
                stokGuncelle.Parameters.AddWithValue("@id", urunId);
                stokGuncelle.ExecuteNonQuery();

                
                SqlCommand hareketEkle = new SqlCommand(
                    @"INSERT INTO StokHareketleri 
                      (UrunId, HareketTuru, Miktar, Aciklama)
                      VALUES (@urunId, @tur, @miktar, @aciklama)", baglanti);

                hareketEkle.Parameters.AddWithValue("@urunId", urunId);
                hareketEkle.Parameters.AddWithValue("@tur", hareketTuru);
                hareketEkle.Parameters.AddWithValue("@miktar", islemMiktari);
                hareketEkle.Parameters.AddWithValue("@aciklama",
                    string.IsNullOrWhiteSpace(txtAciklama.Text)
                        ? DBNull.Value
                        : txtAciklama.Text);

                hareketEkle.ExecuteNonQuery();
            }

            MessageBox.Show("Stok işlemi başarıyla kaydedildi.");

            
            txtMiktar.Clear();
            txtAciklama.Clear();
            cmbUrun.SelectedIndex = -1;
            rbGiris.Checked = false;
            rbCikis.Checked = false;

            
            StokHareketleriniListele();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormAnaMenu anaMenu = new FormAnaMenu();
            anaMenu.Show();
            this.Close();
        }
    }
}
