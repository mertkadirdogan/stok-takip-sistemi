using Microsoft.Data.SqlClient;
using StokTakipSistemi.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StokTakipSistemi
{
    public partial class FormKullaniciIslemleri : Form
    {
        public FormKullaniciIslemleri()
        {
            InitializeComponent();
        }

        private void FormKullaniciIslemleri_Load(object sender, EventArgs e)
        {
            KullanicilariListele();

            Veritabani vt = new Veritabani();
            dgvKullanicilar.DataSource = vt.KullaniciListele();
            cmbRol.Items.Clear();
            cmbRol.Items.Add("ADMIN");
            cmbRol.Items.Add("KULLANICI");
            cmbRol.SelectedIndex = 1;

        }

        private void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString();

            if (kullaniciAdi == "" || sifre == "" || rol == null)
            {
                MessageBox.Show("Tüm alanları doldurunuz.");
                return;
            }

            Veritabani vt = new Veritabani();
            bool sonuc = vt.KullaniciEkle(kullaniciAdi, sifre, rol);

            if (sonuc)
            {
                MessageBox.Show("Kullanıcı başarıyla eklendi.");
                dgvKullanicilar.DataSource = vt.KullaniciListele();

                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                cmbRol.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("Kullanıcı eklenemedi.");
            }
        }
        private void KullanicilariListele()
        {
            Veritabani vt = new Veritabani();

            using (SqlConnection baglanti = vt.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = @"SELECT 
                            KullaniciId,
                            KullaniciAdi,
                            Rol
                       FROM Kullanici";

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKullanicilar.DataSource = dt;

                
                dgvKullanicilar.Columns["KullaniciId"].Visible = false;
                dgvKullanicilar.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
            }
        }


        private void btnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı seçiniz.");
                return;
            }

            int kullaniciId = Convert.ToInt32(
                dgvKullanicilar.SelectedRows[0].Cells["KullaniciId"].Value
            );

            string kullaniciAdi =
                dgvKullanicilar.SelectedRows[0].Cells["KullaniciAdi"].Value.ToString();

            string rol =
                dgvKullanicilar.SelectedRows[0].Cells["Rol"].Value.ToString();

            Veritabani vt = new Veritabani();
            if (rol == "ADMIN")
            {
                int adminSayisi = vt.AdminSayisiGetir();

                if (adminSayisi <= 1)
                {
                    MessageBox.Show(
                        "Sistemde en az bir ADMIN bulunmak zorundadır.\nSon admin silinemez.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            DialogResult sonuc = MessageBox.Show(
                $"{kullaniciAdi} kullanıcısını silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (sonuc != DialogResult.Yes)
                return;

            bool silindi = vt.KullaniciSil(kullaniciId);

            if (silindi)
            {
                MessageBox.Show("Kullanıcı başarıyla silindi.");
                KullanicilariListele();
            }
            else
            {
                MessageBox.Show("Kullanıcı silinirken hata oluştu.");
            }
        }
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }

            this.Close();
        }
    }
}
