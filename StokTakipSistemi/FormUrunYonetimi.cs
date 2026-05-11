using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StokTakipSistemi
{
    public partial class FormUrunYonetimi : Form
    {
        string baglantiCumlesi =
        @"Server=DESKTOP-LTD6V1K\SQLEXPRESS;
          Database=StokTakipDB;
          Trusted_Connection=True;
          TrustServerCertificate=True;";

        int secilenUrunId = 0;
        DataTable dtUrunler = new DataTable();

        public FormUrunYonetimi()
        {
            InitializeComponent();
        }
        private void FormUrunYonetimi_Load(object sender, EventArgs e)
        {

            dgvUrunler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                              | AnchorStyles.Left | AnchorStyles.Right;

            UrunleriListele();
        }

        private void UrunleriListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Urunler", baglanti);

                dtUrunler.Clear();
                da.Fill(dtUrunler);
                dgvUrunler.DataSource = dtUrunler;

                
                if (dgvUrunler.Columns["UrunId"] != null)
                    dgvUrunler.Columns["UrunId"].Visible = false;

               
                dgvUrunler.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvUrunler.RowTemplate.Height = 34;

                dgvUrunler.DefaultCellStyle.Font =
                    new Font("Segoe UI", 10);

                dgvUrunler.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dgvUrunler.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgvUrunler.Columns["UrunKodu"].HeaderText = "Ürün Kodu";
                dgvUrunler.Columns["Fiyat"].HeaderText = "Fiyat";
                dgvUrunler.Columns["Miktar"].HeaderText = "Miktar";
                dgvUrunler.Columns["Tedarikci"].HeaderText = "Tedarikçi";
                dgvUrunler.Columns["KritikStok"].HeaderText = "Kritik Stok";

                dgvUrunler.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvUrunler.MultiSelect = false;
                dgvUrunler.Columns["UrunAdi"].Width = 200;
                dgvUrunler.Columns["Tedarikci"].Width = 150;
                dgvUrunler.Columns["UrunKodu"].Width = 60;
                dgvUrunler.Columns["Miktar"].Width = 70;
                dgvUrunler.Columns["Fiyat"].Width = 75;
                dgvUrunler.Columns["KritikStok"].Width = 75;

                if (dgvUrunler.Columns["Miktar"] != null)
                {
                    dgvUrunler.Columns["Miktar"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvUrunler.Columns["Fiyat"] != null)
                {
                    dgvUrunler.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
                }
            }
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];

            secilenUrunId = Convert.ToInt32(satir.Cells["UrunId"].Value);

            txtUrunAdi.Text = satir.Cells["UrunAdi"].Value?.ToString();
            txtUrunKodu.Text = satir.Cells["UrunKodu"].Value?.ToString();
            txtFiyat.Text = satir.Cells["Fiyat"].Value?.ToString();
            txtMiktar.Text = satir.Cells["Miktar"].Value?.ToString();
            txtTedarikci.Text = satir.Cells["Tedarikci"].Value?.ToString();

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"INSERT INTO Urunler
            (UrunAdi, UrunKodu, Fiyat, Miktar, Tedarikci)
            VALUES (@UrunAdi, @UrunKodu, @Fiyat, @Miktar, @Tedarikci)";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
                    komut.Parameters.AddWithValue("@UrunKodu", txtUrunKodu.Text);
                    komut.Parameters.AddWithValue("@Fiyat", decimal.Parse(txtFiyat.Text));
                    komut.Parameters.AddWithValue("@Miktar", int.Parse(txtMiktar.Text));
                    komut.Parameters.AddWithValue("@Tedarikci", txtTedarikci.Text);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                UrunleriListele();
                MessageBox.Show("Ürün eklendi.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu ürün kodu zaten kayıtlı. Lütfen farklı bir ürün kodu girin.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenUrunId == 0) return;

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = @"UPDATE Urunler SET
                UrunAdi=@UrunAdi,
                UrunKodu=@UrunKodu,
                Fiyat=@Fiyat,
                Miktar=@Miktar,
                Tedarikci=@Tedarikci
                WHERE UrunId=@UrunId";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
                komut.Parameters.AddWithValue("@UrunKodu", txtUrunKodu.Text);
                komut.Parameters.AddWithValue("@Fiyat", decimal.Parse(txtFiyat.Text));
                komut.Parameters.AddWithValue("@Miktar", int.Parse(txtMiktar.Text));
                komut.Parameters.AddWithValue("@Tedarikci", txtTedarikci.Text);
                komut.Parameters.AddWithValue("@UrunId", secilenUrunId);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }

            UrunleriListele();
            MessageBox.Show("Ürün güncellendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenUrunId == 0) return;

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlCommand komut =
                    new SqlCommand("DELETE FROM Urunler WHERE UrunId=@id", baglanti);

                komut.Parameters.AddWithValue("@id", secilenUrunId);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }

            UrunleriListele();
            btnTemizle_Click(null, null);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtUrunAdi.Clear();
            txtUrunKodu.Clear();
            txtFiyat.Clear();
            txtMiktar.Clear();
            txtTedarikci.Clear();
            secilenUrunId = 0;
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtArama.Text.Trim();

            if (string.IsNullOrEmpty(aranan))
            {
                dgvUrunler.DataSource = dtUrunler;
                return;
            }

            DataView dv = new DataView(dtUrunler);
            dv.RowFilter =
                $"UrunAdi LIKE '%{aranan}%' OR UrunKodu LIKE '%{aranan}%'";
            dgvUrunler.DataSource = dv;
        }

        private void dgvUrunler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUrunler.Rows)
            {
                if (row.Cells["Miktar"].Value == null || row.Cells["KritikStok"].Value == null)
                    continue;

                int miktar = Convert.ToInt32(row.Cells["Miktar"].Value);
                int kritikStok = Convert.ToInt32(row.Cells["KritikStok"].Value);

                if (miktar <= kritikStok)
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
    }


}
