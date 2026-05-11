namespace StokTakipSistemi
{
    partial class FormGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGiris));
            label1 = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnGirisYap = new RButton();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            rPanel1 = new RPanel();
            rPanel3 = new RPanel();
            rPanel2 = new RPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            rPanel1.SuspendLayout();
            rPanel3.SuspendLayout();
            rPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(13, 125);
            label1.Name = "label1";
            label1.Size = new Size(437, 45);
            label1.TabIndex = 0;
            label1.Text = "Stok Takip Sistemi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.FromArgb(26, 37, 58);
            txtKullaniciAdi.BorderStyle = BorderStyle.None;
            txtKullaniciAdi.Cursor = Cursors.IBeam;
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.ForeColor = Color.Silver;
            txtKullaniciAdi.Location = new Point(34, 10);
            txtKullaniciAdi.Margin = new Padding(30, 3, 3, 3);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(203, 25);
            txtKullaniciAdi.TabIndex = 1;
            txtKullaniciAdi.Text = "Kullanıcı Adı";
            txtKullaniciAdi.Enter += txtKullaniciAdi_Enter;
            txtKullaniciAdi.Leave += txtKullaniciAdi_Leave;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(26, 37, 58);
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Cursor = Cursors.IBeam;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.ForeColor = Color.Silver;
            txtSifre.Location = new Point(34, 11);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(203, 25);
            txtSifre.TabIndex = 2;
            txtSifre.Text = "Şifre";
            txtSifre.Enter += txtSifre_Enter;
            txtSifre.Leave += txtSifre_Leave;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(30, 136, 229);
            btnGirisYap.BorderRadius = 20;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(110, 416);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(250, 50);
            btnGirisYap.TabIndex = 7;
            btnGirisYap.Text = "Giriş";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(7, 11);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(24, 24);
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(10, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(24, 24);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // rPanel1
            // 
            rPanel1.BackColor = Color.FromArgb(26, 37, 58);
            rPanel1.BorderColor = Color.White;
            rPanel1.BorderRadius = 30;
            rPanel1.Controls.Add(rPanel3);
            rPanel1.Controls.Add(rPanel2);
            rPanel1.Controls.Add(btnGirisYap);
            rPanel1.Controls.Add(label1);
            rPanel1.ForeColor = Color.Black;
            rPanel1.Location = new Point(375, 75);
            rPanel1.Name = "rPanel1";
            rPanel1.Padding = new Padding(10);
            rPanel1.Size = new Size(450, 550);
            rPanel1.TabIndex = 7;
            // 
            // rPanel3
            // 
            rPanel3.BackColor = Color.FromArgb(26, 37, 58);
            rPanel3.BorderColor = Color.FromArgb(30, 136, 229);
            rPanel3.BorderRadius = 30;
            rPanel3.Controls.Add(pictureBox2);
            rPanel3.Controls.Add(txtSifre);
            rPanel3.ForeColor = Color.Black;
            rPanel3.Location = new Point(110, 319);
            rPanel3.Name = "rPanel3";
            rPanel3.Padding = new Padding(10, 0, 10, 0);
            rPanel3.Size = new Size(250, 45);
            rPanel3.TabIndex = 9;
            // 
            // rPanel2
            // 
            rPanel2.BackColor = Color.FromArgb(26, 37, 58);
            rPanel2.BorderColor = Color.FromArgb(30, 136, 229);
            rPanel2.BorderRadius = 30;
            rPanel2.Controls.Add(pictureBox1);
            rPanel2.Controls.Add(txtKullaniciAdi);
            rPanel2.ForeColor = Color.Black;
            rPanel2.Location = new Point(110, 235);
            rPanel2.Name = "rPanel2";
            rPanel2.Padding = new Padding(10, 0, 10, 0);
            rPanel2.Size = new Size(250, 45);
            rPanel2.TabIndex = 8;
            // 
            // FormGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1200, 700);
            Controls.Add(rPanel1);
            Name = "FormGiris";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            rPanel1.ResumeLayout(false);
            rPanel3.ResumeLayout(false);
            rPanel3.PerformLayout();
            rPanel2.ResumeLayout(false);
            rPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private RButton btnGirisYap;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private RPanel rPanel1;
        private RPanel rPanel2;
        private RPanel rPanel3;
    }
}