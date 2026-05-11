
namespace StokTakipSistemi
{
    partial class FormUrunYonetimi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUrunYonetimi));
            label1 = new Label();
            label2 = new Label();
            txtUrunAdi = new TextBox();
            txtUrunKodu = new TextBox();
            txtFiyat = new TextBox();
            txtMiktar = new TextBox();
            txtTedarikci = new TextBox();
            txtArama = new TextBox();
            rPanel1 = new RPanel();
            dgvUrunler = new DataGridView();
            btnAra = new RButton();
            rPanel8 = new RPanel();
            btnTemizle = new RButton();
            btnSil = new RButton();
            btnGuncelle = new RButton();
            btnKaydet = new RButton();
            rPanel6 = new RPanel();
            label10 = new Label();
            rPanel5 = new RPanel();
            label9 = new Label();
            rPanel4 = new RPanel();
            label4 = new Label();
            rPanel2 = new RPanel();
            label8 = new Label();
            rPanel3 = new RPanel();
            button1 = new Button();
            rPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            rPanel8.SuspendLayout();
            rPanel6.SuspendLayout();
            rPanel5.SuspendLayout();
            rPanel4.SuspendLayout();
            rPanel2.SuspendLayout();
            rPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(64, 64, 64);
            label1.Location = new Point(120, 65);
            label1.Name = "label1";
            label1.Size = new Size(263, 35);
            label1.TabIndex = 0;
            label1.Text = "Ürün Yönetimi Ekranı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(30, 28);
            label2.Name = "label2";
            label2.Size = new Size(78, 23);
            label2.TabIndex = 1;
            label2.Text = "Ürün Adı";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.BorderStyle = BorderStyle.None;
            txtUrunAdi.Location = new Point(13, 8);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(224, 20);
            txtUrunAdi.TabIndex = 6;
            // 
            // txtUrunKodu
            // 
            txtUrunKodu.BorderStyle = BorderStyle.None;
            txtUrunKodu.Location = new Point(13, 8);
            txtUrunKodu.Name = "txtUrunKodu";
            txtUrunKodu.Size = new Size(160, 20);
            txtUrunKodu.TabIndex = 7;
            // 
            // txtFiyat
            // 
            txtFiyat.BorderStyle = BorderStyle.None;
            txtFiyat.Location = new Point(13, 8);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(160, 20);
            txtFiyat.TabIndex = 8;
            // 
            // txtMiktar
            // 
            txtMiktar.BorderStyle = BorderStyle.None;
            txtMiktar.Location = new Point(13, 8);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(160, 20);
            txtMiktar.TabIndex = 9;
            // 
            // txtTedarikci
            // 
            txtTedarikci.BorderStyle = BorderStyle.None;
            txtTedarikci.Location = new Point(13, 8);
            txtTedarikci.Name = "txtTedarikci";
            txtTedarikci.Size = new Size(160, 20);
            txtTedarikci.TabIndex = 10;
            // 
            // txtArama
            // 
            txtArama.BorderStyle = BorderStyle.None;
            txtArama.Location = new Point(11, 7);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(162, 20);
            txtArama.TabIndex = 19;
            // 
            // rPanel1
            // 
            rPanel1.BackColor = Color.White;
            rPanel1.BorderColor = Color.White;
            rPanel1.BorderRadius = 30;
            rPanel1.Controls.Add(dgvUrunler);
            rPanel1.Controls.Add(btnAra);
            rPanel1.Controls.Add(rPanel8);
            rPanel1.Controls.Add(btnTemizle);
            rPanel1.Controls.Add(btnSil);
            rPanel1.Controls.Add(btnGuncelle);
            rPanel1.Controls.Add(btnKaydet);
            rPanel1.Controls.Add(rPanel6);
            rPanel1.Controls.Add(label10);
            rPanel1.Controls.Add(rPanel5);
            rPanel1.Controls.Add(label9);
            rPanel1.Controls.Add(rPanel4);
            rPanel1.Controls.Add(label4);
            rPanel1.Controls.Add(rPanel2);
            rPanel1.Controls.Add(label8);
            rPanel1.Controls.Add(rPanel3);
            rPanel1.Controls.Add(label2);
            rPanel1.ForeColor = Color.FromArgb(65, 75, 95);
            rPanel1.Location = new Point(100, 155);
            rPanel1.Name = "rPanel1";
            rPanel1.Padding = new Padding(15);
            rPanel1.Size = new Size(1000, 405);
            rPanel1.TabIndex = 21;
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToDeleteRows = false;
            dgvUrunler.AllowUserToResizeColumns = false;
            dgvUrunler.AllowUserToResizeRows = false;
            dgvUrunler.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvUrunler.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SeaGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.SeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.EnableHeadersVisualStyles = false;
            dgvUrunler.Location = new Point(337, 72);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.RowHeadersVisible = false;
            dgvUrunler.RowHeadersWidth = 51;
            dgvUrunler.Size = new Size(645, 293);
            dgvUrunler.TabIndex = 40;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            dgvUrunler.DataBindingComplete += dgvUrunler_DataBindingComplete;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.FromArgb(26, 37, 58);
            btnAra.BorderRadius = 20;
            btnAra.FlatAppearance.BorderSize = 0;
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.Font = new Font("Segoe UI Symbol", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(872, 31);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(84, 32);
            btnAra.TabIndex = 39;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click;
            // 
            // rPanel8
            // 
            rPanel8.BackColor = Color.Transparent;
            rPanel8.BorderColor = Color.Gainsboro;
            rPanel8.BorderRadius = 20;
            rPanel8.Controls.Add(txtArama);
            rPanel8.ForeColor = Color.Black;
            rPanel8.Location = new Point(680, 28);
            rPanel8.Name = "rPanel8";
            rPanel8.Padding = new Padding(10, 0, 10, 0);
            rPanel8.Size = new Size(186, 35);
            rPanel8.TabIndex = 38;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.Crimson;
            btnTemizle.BorderRadius = 15;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(186, 325);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(141, 40);
            btnTemizle.TabIndex = 36;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Crimson;
            btnSil.BorderRadius = 15;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(39, 325);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(141, 40);
            btnSil.TabIndex = 35;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.RoyalBlue;
            btnGuncelle.BorderRadius = 15;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(186, 279);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(141, 40);
            btnGuncelle.TabIndex = 33;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.RoyalBlue;
            btnKaydet.BorderRadius = 15;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(39, 279);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(141, 40);
            btnKaydet.TabIndex = 31;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // rPanel6
            // 
            rPanel6.BackColor = Color.Transparent;
            rPanel6.BorderColor = Color.Gainsboro;
            rPanel6.BorderRadius = 20;
            rPanel6.Controls.Add(txtTedarikci);
            rPanel6.ForeColor = Color.Black;
            rPanel6.Location = new Point(120, 219);
            rPanel6.Name = "rPanel6";
            rPanel6.Padding = new Padding(10, 0, 10, 0);
            rPanel6.Size = new Size(186, 35);
            rPanel6.TabIndex = 30;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(30, 236);
            label10.Name = "label10";
            label10.Size = new Size(76, 23);
            label10.TabIndex = 29;
            label10.Text = "Tedarikçi";
            // 
            // rPanel5
            // 
            rPanel5.BackColor = Color.Transparent;
            rPanel5.BorderColor = Color.Gainsboro;
            rPanel5.BorderRadius = 20;
            rPanel5.Controls.Add(txtMiktar);
            rPanel5.ForeColor = Color.Black;
            rPanel5.Location = new Point(120, 176);
            rPanel5.Name = "rPanel5";
            rPanel5.Padding = new Padding(10, 0, 10, 0);
            rPanel5.Size = new Size(186, 35);
            rPanel5.TabIndex = 28;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(30, 189);
            label9.Name = "label9";
            label9.Size = new Size(60, 23);
            label9.TabIndex = 27;
            label9.Text = "Miktar";
            // 
            // rPanel4
            // 
            rPanel4.BackColor = Color.Transparent;
            rPanel4.BorderColor = Color.Gainsboro;
            rPanel4.BorderRadius = 20;
            rPanel4.Controls.Add(txtUrunKodu);
            rPanel4.ForeColor = Color.Black;
            rPanel4.Location = new Point(120, 90);
            rPanel4.Name = "rPanel4";
            rPanel4.Padding = new Padding(10, 0, 10, 0);
            rPanel4.Size = new Size(186, 35);
            rPanel4.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(30, 100);
            label4.Name = "label4";
            label4.Size = new Size(93, 23);
            label4.TabIndex = 25;
            label4.Text = "Ürün Kodu";
            // 
            // rPanel2
            // 
            rPanel2.BackColor = Color.Transparent;
            rPanel2.BorderColor = Color.Gainsboro;
            rPanel2.BorderRadius = 20;
            rPanel2.Controls.Add(txtFiyat);
            rPanel2.ForeColor = Color.Black;
            rPanel2.Location = new Point(120, 131);
            rPanel2.Name = "rPanel2";
            rPanel2.Padding = new Padding(10, 0, 10, 0);
            rPanel2.Size = new Size(186, 35);
            rPanel2.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(30, 141);
            label8.Name = "label8";
            label8.Size = new Size(47, 23);
            label8.TabIndex = 23;
            label8.Text = "Fiyat";
            // 
            // rPanel3
            // 
            rPanel3.BackColor = Color.Transparent;
            rPanel3.BorderColor = Color.Gainsboro;
            rPanel3.BorderRadius = 20;
            rPanel3.Controls.Add(txtUrunAdi);
            rPanel3.ForeColor = Color.Black;
            rPanel3.Location = new Point(25, 49);
            rPanel3.Name = "rPanel3";
            rPanel3.Padding = new Padding(10, 0, 10, 0);
            rPanel3.Size = new Size(281, 35);
            rPanel3.TabIndex = 22;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(245, 247, 251);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(77, 54);
            button1.TabIndex = 18;
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnAnaMenu_Click;
            // 
            // FormUrunYonetimi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1182, 653);
            Controls.Add(rPanel1);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "FormUrunYonetimi";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormUrunYonetimi_Load;
            rPanel1.ResumeLayout(false);
            rPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            rPanel8.ResumeLayout(false);
            rPanel8.PerformLayout();
            rPanel6.ResumeLayout(false);
            rPanel6.PerformLayout();
            rPanel5.ResumeLayout(false);
            rPanel5.PerformLayout();
            rPanel4.ResumeLayout(false);
            rPanel4.PerformLayout();
            rPanel2.ResumeLayout(false);
            rPanel2.PerformLayout();
            rPanel3.ResumeLayout(false);
            rPanel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUrunAdi;
        private TextBox txtUrunKodu;
        private TextBox txtFiyat;
        private TextBox txtMiktar;
        private TextBox txtTedarikci;
        private TextBox txtArama;
        
        private RPanel rPanel1;
        private RPanel rPanel3;
        private Label label8;
        private RPanel rPanel2;
        private Label label4;
        private RPanel rPanel4;
        private Label label9;
        private RPanel rPanel5;
        private RPanel rPanel6;
        private Label label10;
        private RButton btnKaydet;
        private RButton btnGuncelle;
        private RButton btnSil;
        private RButton btnTemizle;
        private RPanel rPanel8;
        private RButton btnAra;
        private Button button1;
        private DataGridView dgvUrunler;
    }
}