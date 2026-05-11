
namespace StokTakipSistemi
{
    partial class FormAnaMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAnaMenu));
            label1 = new Label();
            btnÜrünYönetimi = new RPanel();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            rPanel1 = new RPanel();
            label8 = new Label();
            label7 = new Label();
            pictureBox3 = new PictureBox();
            rPanel2 = new RPanel();
            label11 = new Label();
            label6 = new Label();
            pictureBox5 = new PictureBox();
            rPanel3 = new RPanel();
            label9 = new Label();
            label3 = new Label();
            pictureBox4 = new PictureBox();
            rPanel4 = new RPanel();
            label10 = new Label();
            label5 = new Label();
            pictureBox2 = new PictureBox();
            btnÜrünYönetimi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            rPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            rPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            rPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            rPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(64, 64, 64);
            label1.Location = new Point(120, 65);
            label1.Name = "label1";
            label1.Size = new Size(162, 41);
            label1.TabIndex = 0;
            label1.Text = "Ana Menü";
            // 
            // btnÜrünYönetimi
            // 
            btnÜrünYönetimi.BackColor = Color.FromArgb(26, 37, 58);
            btnÜrünYönetimi.BorderColor = Color.White;
            btnÜrünYönetimi.BorderRadius = 30;
            btnÜrünYönetimi.Controls.Add(label4);
            btnÜrünYönetimi.Controls.Add(pictureBox1);
            btnÜrünYönetimi.Controls.Add(label2);
            btnÜrünYönetimi.ForeColor = Color.Black;
            btnÜrünYönetimi.Location = new Point(120, 170);
            btnÜrünYönetimi.Name = "btnÜrünYönetimi";
            btnÜrünYönetimi.Padding = new Padding(10);
            btnÜrünYönetimi.Size = new Size(250, 120);
            btnÜrünYönetimi.TabIndex = 6;
            btnÜrünYönetimi.Click += btnUrunYonetimi_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.FromArgb(176, 190, 200);
            label4.Location = new Point(74, 57);
            label4.Name = "label4";
            label4.Size = new Size(111, 34);
            label4.TabIndex = 2;
            label4.Text = "Yeni ürün ekle, \r\nsil veya güncelle.";
            label4.Click += btnUrunYonetimi_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 64);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += btnUrunYonetimi_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(74, 27);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 0;
            label2.Text = "Ürün Yönetimi";
            label2.Click += btnUrunYonetimi_Click;
            // 
            // rPanel1
            // 
            rPanel1.BackColor = Color.FromArgb(26, 37, 58);
            rPanel1.BorderColor = Color.White;
            rPanel1.BorderRadius = 30;
            rPanel1.Controls.Add(label8);
            rPanel1.Controls.Add(label7);
            rPanel1.Controls.Add(pictureBox3);
            rPanel1.ForeColor = Color.Black;
            rPanel1.Location = new Point(450, 170);
            rPanel1.Name = "rPanel1";
            rPanel1.Padding = new Padding(10);
            rPanel1.Size = new Size(250, 120);
            rPanel1.TabIndex = 7;
            rPanel1.Click += btnStokIslemleri_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label8.ForeColor = Color.FromArgb(176, 190, 200);
            label8.Location = new Point(74, 57);
            label8.Name = "label8";
            label8.Size = new Size(115, 34);
            label8.TabIndex = 3;
            label8.Text = "Stok giriş ve çıkış \r\nhareketlerini yap.";
            label8.Click += btnStokIslemleri_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(74, 27);
            label7.Name = "label7";
            label7.Size = new Size(132, 25);
            label7.TabIndex = 2;
            label7.Text = "Stok İşlemleri";
            label7.Click += btnStokIslemleri_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(13, 27);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(64, 64);
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            pictureBox3.Click += btnStokIslemleri_Click;
            // 
            // rPanel2
            // 
            rPanel2.BackColor = Color.FromArgb(26, 37, 58);
            rPanel2.BorderColor = Color.White;
            rPanel2.BorderRadius = 30;
            rPanel2.Controls.Add(label11);
            rPanel2.Controls.Add(label6);
            rPanel2.Controls.Add(pictureBox5);
            rPanel2.ForeColor = Color.Black;
            rPanel2.Location = new Point(450, 340);
            rPanel2.Name = "rPanel2";
            rPanel2.Padding = new Padding(10);
            rPanel2.Size = new Size(250, 120);
            rPanel2.TabIndex = 8;
            rPanel2.Click += btnCikis_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label11.ForeColor = Color.FromArgb(176, 190, 200);
            label11.Location = new Point(74, 57);
            label11.Name = "label11";
            label11.Size = new Size(123, 51);
            label11.TabIndex = 6;
            label11.Text = "Oturumu kapat ve \r\nuygulamadan ayrıl.\r\n\r\n";
            label11.Click += btnCikis_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(74, 27);
            label6.Name = "label6";
            label6.Size = new Size(53, 25);
            label6.TabIndex = 4;
            label6.Text = "Çıkış";
            label6.Click += btnCikis_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(13, 27);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(64, 64);
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            pictureBox5.Click += btnCikis_Click;
            // 
            // rPanel3
            // 
            rPanel3.BackColor = Color.FromArgb(26, 37, 58);
            rPanel3.BorderColor = Color.White;
            rPanel3.BorderRadius = 30;
            rPanel3.Controls.Add(label9);
            rPanel3.Controls.Add(label3);
            rPanel3.Controls.Add(pictureBox4);
            rPanel3.ForeColor = Color.Black;
            rPanel3.Location = new Point(780, 170);
            rPanel3.Name = "rPanel3";
            rPanel3.Padding = new Padding(10);
            rPanel3.Size = new Size(250, 120);
            rPanel3.TabIndex = 9;
            rPanel3.Click += btnRaporlama_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label9.ForeColor = Color.FromArgb(176, 190, 200);
            label9.Location = new Point(74, 57);
            label9.Name = "label9";
            label9.Size = new Size(116, 34);
            label9.TabIndex = 4;
            label9.Text = "Detaylı giriş-çıkış \r\nve stok raporları.";
            label9.Click += btnRaporlama_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(74, 27);
            label3.Name = "label3";
            label3.Size = new Size(108, 25);
            label3.TabIndex = 3;
            label3.Text = "Raporlama";
            label3.Click += btnRaporlama_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(13, 27);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(64, 64);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            pictureBox4.Click += btnRaporlama_Click;
            // 
            // rPanel4
            // 
            rPanel4.BackColor = Color.FromArgb(26, 37, 58);
            rPanel4.BorderColor = Color.White;
            rPanel4.BorderRadius = 30;
            rPanel4.Controls.Add(label10);
            rPanel4.Controls.Add(label5);
            rPanel4.Controls.Add(pictureBox2);
            rPanel4.ForeColor = Color.Black;
            rPanel4.Location = new Point(120, 340);
            rPanel4.Name = "rPanel4";
            rPanel4.Padding = new Padding(10);
            rPanel4.Size = new Size(250, 120);
            rPanel4.TabIndex = 10;
            rPanel4.Click += btnKullaniciYonetimi_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label10.ForeColor = Color.FromArgb(176, 190, 200);
            label10.Location = new Point(74, 57);
            label10.Name = "label10";
            label10.Size = new Size(159, 17);
            label10.TabIndex = 5;
            label10.Text = "Kullanıcı yönetim ekranı.\r\n";
            label10.Click += btnKullaniciYonetimi_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(74, 27);
            label5.Name = "label5";
            label5.Size = new Size(170, 25);
            label5.TabIndex = 3;
            label5.Text = "Kullanıcı Yönetimi";
            label5.Click += btnKullaniciYonetimi_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(13, 27);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 64);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Click += btnKullaniciYonetimi_Click;
            // 
            // FormAnaMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1182, 653);
            Controls.Add(rPanel4);
            Controls.Add(rPanel3);
            Controls.Add(rPanel2);
            Controls.Add(rPanel1);
            Controls.Add(btnÜrünYönetimi);
            Controls.Add(label1);
            Name = "FormAnaMenu";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            btnÜrünYönetimi.ResumeLayout(false);
            btnÜrünYönetimi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            rPanel1.ResumeLayout(false);
            rPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            rPanel2.ResumeLayout(false);
            rPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            rPanel3.ResumeLayout(false);
            rPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            rPanel4.ResumeLayout(false);
            rPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label label1;
        private RPanel btnÜrünYönetimi;
        private Label label2;
        private RPanel rPanel1;
        private RPanel rPanel2;
        private RPanel rPanel3;
        private RPanel rPanel4;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Label label7;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label4;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
    }
}