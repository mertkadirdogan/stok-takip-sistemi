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
    public partial class FormAnaMenu : Form
    {
        public FormAnaMenu()
        {
            InitializeComponent();
        }

        private void btnUrunYonetimi_Click(object sender, EventArgs e)
        {
            FormUrunYonetimi frm = new FormUrunYonetimi();
            frm.Owner = this;
            frm.Show();
            this.Hide();

        }
        private void btnKullaniciYonetimi_Click(object sender, EventArgs e)
        {
            if (Oturum.Rol != "ADMIN")
            {
                MessageBox.Show("Bu alana erişim yetkiniz bulunmamaktadır.");
                return;
            }

            FormKullaniciIslemleri frm = new FormKullaniciIslemleri();
            frm.Show();
        }

        private void btnStokIslemleri_Click(object sender, EventArgs e)
        {
            FormStokIslemleri frm = new FormStokIslemleri();
            frm.Show();
            this.Close();
        }

        private void btnRaporlama_Click(object sender, EventArgs e)
        {
            FormRaporlama frm = new FormRaporlama();
            frm.Owner = this;
            frm.Show();
            this.Hide();
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
