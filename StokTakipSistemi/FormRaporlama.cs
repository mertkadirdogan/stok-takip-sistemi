using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Drawing;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StokTakipSistemi
{
    public partial class FormRaporlama : Form
    {
        string baglantiCumlesi =
        @"Server=DESKTOP-LTD6V1K\SQLEXPRESS;
        Database=StokTakipDB;
        Trusted_Connection=True;
        TrustServerCertificate=True;";

        public FormRaporlama()
        {
            InitializeComponent();
        }

        private void FormRaporlama_Load(object sender, EventArgs e)
        {
            cmbRaporTuru.Items.Clear();
            cmbRaporTuru.Items.Add("Stok Durum Raporu");
            cmbRaporTuru.Items.Add("Stok Giriş Raporu");
            cmbRaporTuru.Items.Add("Stok Çıkış Raporu");
            cmbRaporTuru.SelectedIndex = 0;

            if (dgvRapor.Columns.Contains("Ürün Kodu"))
                dgvRapor.Columns["Ürün Kodu"].Width = 130;

            if (dgvRapor.Columns.Contains("Stok Miktarı"))
                dgvRapor.Columns["Stok Miktarı"].Width = 120;

            if (dgvRapor.Columns.Contains("Fiyat"))
                dgvRapor.Columns["Fiyat"].Width = 130;

            if (dgvRapor.Columns.Contains("Kritik Stok"))
                dgvRapor.Columns["Kritik Stok"].Width = 120;

        }

        void StokDurumRaporuGetir()
        {
            using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            UrunAdi   AS [Ürün Adı],
            UrunKodu AS [Ürün Kodu],
            Miktar   AS [Stok Miktarı],
            Fiyat    AS [Fiyat],
            KritikStok AS [Kritik Stok]
          FROM Urunler", baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRapor.DataSource = dt;
            dgvRapor.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
            dgvRapor.Columns["Ürün Adı"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        }

        void StokGirisRaporuGetir()
        {
            using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            SqlDataAdapter da = new SqlDataAdapter(
                                @"SELECT 
    U.UrunAdi AS [Ürün Adı],
    SH.Miktar AS [Miktar],
    SH.Tarih  AS [Tarih],
    SH.Aciklama AS [Açıklama],
    SH.HareketTuru AS [Hareket Türü]
FROM StokHareketleri SH
INNER JOIN Urunler U ON U.UrunId = SH.UrunId
WHERE SH.HareketTuru = 'GIRIS'
AND SH.Tarih BETWEEN @b AND @t
ORDER BY SH.Tarih DESC", baglanti);

            da.SelectCommand.Parameters.AddWithValue("@b", dtBaslangic.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@t", dtBitis.Value.Date.AddDays(1).AddSeconds(-1));

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRapor.DataSource = dt;
            dgvRapor.Columns["Ürün Adı"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        }

        void StokCikisRaporuGetir()
        {
            using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
    U.UrunAdi AS [Ürün Adı],
    SH.Miktar AS [Miktar],
    SH.Tarih  AS [Tarih],
    SH.Aciklama AS [Açıklama],
    SH.HareketTuru AS [Hareket Türü]
FROM StokHareketleri SH
INNER JOIN Urunler U ON U.UrunId = SH.UrunId
WHERE SH.HareketTuru = 'CIKIS'
AND SH.Tarih BETWEEN @b AND @t
ORDER BY SH.Tarih DESC", baglanti);

            da.SelectCommand.Parameters.AddWithValue("@b", dtBaslangic.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@t", dtBitis.Value.Date.AddDays(1).AddSeconds(-1));

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRapor.DataSource = dt;
            dgvRapor.Columns["Ürün Adı"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnRaporGetir_Click(object sender, EventArgs e)
        {
            if (cmbRaporTuru.SelectedItem == null) return;

            if (cmbRaporTuru.Text == "Stok Durum Raporu")
                StokDurumRaporuGetir();
            else if (cmbRaporTuru.Text == "Stok Giriş Raporu")
                StokGirisRaporuGetir();
            else
                StokCikisRaporuGetir();
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası|*.xlsx",
                FileName = "Rapor_" + DateTime.Now.ToString("yyyyMMdd_HHmm")
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            ExcelPackage.License.SetNonCommercialPersonal("Mert Kadir Doğan");

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet ws = package.Workbook.Worksheets.Add("Rapor");


                ws.PrinterSettings.PaperSize = ePaperSize.A4;
                ws.PrinterSettings.Orientation = eOrientation.Portrait;
                ws.PrinterSettings.HorizontalCentered = true;
                ws.PrinterSettings.Scale = 115;
                ws.PrinterSettings.LeftMargin = 0.4;
                ws.PrinterSettings.RightMargin = 0.4;
                ws.PrinterSettings.TopMargin = 0.6;

                int tabloSutunSayisi = dgvRapor.Columns.Count;
                int excelToplamSutun = 10;

                int baslangicSutun = (excelToplamSutun - tabloSutunSayisi) / 2;
                if (baslangicSutun < 1) baslangicSutun = 1;

                int satir = 1;


                ws.Cells[satir, baslangicSutun, satir, baslangicSutun + tabloSutunSayisi - 1].Merge = true;
                ws.Cells[satir, baslangicSutun].Value = cmbRaporTuru.Text;
                ws.Cells[satir, baslangicSutun].Style.Font.Size = 18;
                ws.Cells[satir, baslangicSutun].Style.Font.Bold = true;
                ws.Cells[satir, baslangicSutun].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                satir += 2;


                ws.Cells[satir, baslangicSutun, satir, baslangicSutun + tabloSutunSayisi - 1].Merge = true;
                ws.Cells[satir, baslangicSutun].Value = $"Tarih Aralığı: {dtBaslangic.Value:dd.MM.yyyy} - {dtBitis.Value:dd.MM.yyyy}";
                ws.Cells[satir, baslangicSutun].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[satir, baslangicSutun].Style.Font.Italic = true;
                satir += 2;


                for (int i = 0; i < tabloSutunSayisi; i++)
                {
                    var hucre = ws.Cells[satir, baslangicSutun + i];
                    hucre.Value = dgvRapor.Columns[i].HeaderText;
                    hucre.Style.Font.Bold = true;
                    hucre.Style.Font.Size = 13;
                    hucre.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    hucre.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    hucre.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    hucre.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }
                satir++;


                foreach (DataGridViewRow row in dgvRapor.Rows)
                {
                    if (row.IsNewRow) continue;

                    for (int j = 0; j < tabloSutunSayisi; j++)
                    {
                        var hucre = ws.Cells[satir, baslangicSutun + j];
                        object veri = row.Cells[j].Value;

                        hucre.Value = veri;


                        if (veri is DateTime)
                        {
                            hucre.Style.Numberformat.Format = "dd.MM.yyyy HH:mm";
                        }

                        hucre.Style.Font.Size = 11;
                        hucre.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    if (dgvRapor.Columns.Contains("KritikStok") && dgvRapor.Columns.Contains("Miktar"))
                    {
                        var cellMiktar = row.Cells["Miktar"].Value;
                        var cellKritik = row.Cells["KritikStok"].Value;

                        if (cellMiktar != null && cellKritik != null)
                        {
                            int stok = Convert.ToInt32(cellMiktar);
                            int kritik = Convert.ToInt32(cellKritik);

                            if (stok <= kritik)
                            {
                                var range = ws.Cells[satir, baslangicSutun, satir, baslangicSutun + tabloSutunSayisi - 1];
                                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                range.Style.Fill.BackgroundColor.SetColor(Color.LightCoral);
                            }
                        }
                    }

                    satir++;
                }


                for (int i = 0; i < tabloSutunSayisi; i++)
                    ws.Column(baslangicSutun + i).Width = 24;

                ws.View.ZoomScale = 120;


                File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                MessageBox.Show("Excel raporu başarıyla oluşturuldu.");
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            dgvRapor.DataSource = null;
            dgvRapor.Rows.Clear();
            dgvRapor.Columns.Clear();

            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today;

            cmbRaporTuru.SelectedIndex = 0;

            lblToplamGiris.Visible = false;
            lblToplamCikis.Visible = false;

            lblToplamGiris.Text = "";
            lblToplamCikis.Text = "";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbRaporTuru_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
