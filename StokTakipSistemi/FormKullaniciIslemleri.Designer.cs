namespace StokTakipSistemi
{
    partial class FormKullaniciIslemleri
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKullaniciIslemleri));
            dgvKullanicilar = new DataGridView();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            cmbRol = new ComboBox();
            button1 = new Button();
            panel1 = new Panel();
            rButton2 = new RButton();
            rButton1 = new RButton();
            rPanel1 = new RPanel();
            rPanel4 = new RPanel();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            panel1.SuspendLayout();
            rPanel1.SuspendLayout();
            rPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.AllowUserToDeleteRows = false;
            dgvKullanicilar.AllowUserToResizeColumns = false;
            dgvKullanicilar.AllowUserToResizeRows = false;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SeaGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKullanicilar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvKullanicilar.DefaultCellStyle = dataGridViewCellStyle2;
            dgvKullanicilar.EnableHeadersVisualStyles = false;
            dgvKullanicilar.GridColor = Color.Gainsboro;
            dgvKullanicilar.Location = new Point(364, 70);
            dgvKullanicilar.MultiSelect = false;
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.RowHeadersVisible = false;
            dgvKullanicilar.RowHeadersWidth = 51;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(545, 235);
            dgvKullanicilar.TabIndex = 1;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BorderStyle = BorderStyle.None;
            txtKullaniciAdi.Location = new Point(13, 5);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(101, 20);
            txtKullaniciAdi.TabIndex = 4;
            // 
            // txtSifre
            // 
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Location = new Point(13, 7);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(101, 20);
            txtSifre.TabIndex = 6;
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(145, 153);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(125, 28);
            cmbRol.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(245, 247, 251);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(77, 54);
            button1.TabIndex = 20;
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnGeriDon_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(rButton2);
            panel1.Controls.Add(rButton1);
            panel1.Controls.Add(rPanel1);
            panel1.Controls.Add(rPanel4);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dgvKullanicilar);
            panel1.Controls.Add(cmbRol);
            panel1.Location = new Point(100, 155);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 405);
            panel1.TabIndex = 21;
            // 
            // rButton2
            // 
            rButton2.BackColor = Color.Crimson;
            rButton2.BorderRadius = 20;
            rButton2.FlatAppearance.BorderSize = 0;
            rButton2.FlatStyle = FlatStyle.Flat;
            rButton2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton2.ForeColor = Color.White;
            rButton2.Location = new Point(83, 255);
            rButton2.Name = "rButton2";
            rButton2.Size = new Size(188, 50);
            rButton2.TabIndex = 30;
            rButton2.Text = "Kullanıcı Sil";
            rButton2.UseVisualStyleBackColor = false;
            rButton2.Click += btnKullaniciSil_Click;
            // 
            // rButton1
            // 
            rButton1.BackColor = Color.RoyalBlue;
            rButton1.BorderRadius = 20;
            rButton1.FlatAppearance.BorderSize = 0;
            rButton1.FlatStyle = FlatStyle.Flat;
            rButton1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton1.ForeColor = Color.White;
            rButton1.Location = new Point(83, 199);
            rButton1.Name = "rButton1";
            rButton1.Size = new Size(188, 50);
            rButton1.TabIndex = 29;
            rButton1.Text = "Kullanıcı Ekle";
            rButton1.UseVisualStyleBackColor = false;
            rButton1.Click += btnKullaniciEkle_Click;
            // 
            // rPanel1
            // 
            rPanel1.BackColor = Color.Transparent;
            rPanel1.BorderColor = Color.Gainsboro;
            rPanel1.BorderRadius = 20;
            rPanel1.Controls.Add(txtSifre);
            rPanel1.ForeColor = Color.Black;
            rPanel1.Location = new Point(145, 112);
            rPanel1.Name = "rPanel1";
            rPanel1.Padding = new Padding(10, 0, 10, 0);
            rPanel1.Size = new Size(127, 35);
            rPanel1.TabIndex = 28;
            // 
            // rPanel4
            // 
            rPanel4.BackColor = Color.Transparent;
            rPanel4.BorderColor = Color.Gainsboro;
            rPanel4.BorderRadius = 20;
            rPanel4.Controls.Add(txtKullaniciAdi);
            rPanel4.ForeColor = Color.Black;
            rPanel4.Location = new Point(144, 70);
            rPanel4.Name = "rPanel4";
            rPanel4.Padding = new Padding(10, 0, 10, 0);
            rPanel4.Size = new Size(127, 35);
            rPanel4.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(95, 158);
            label4.Name = "label4";
            label4.Size = new Size(35, 23);
            label4.TabIndex = 17;
            label4.Text = "Rol";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(94, 117);
            label3.Name = "label3";
            label3.Size = new Size(44, 23);
            label3.TabIndex = 16;
            label3.Text = "Şifre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(35, 75);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 15;
            label1.Text = "Kullanıcı Adı";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(64, 64, 64);
            label6.Location = new Point(120, 65);
            label6.Name = "label6";
            label6.Size = new Size(222, 35);
            label6.TabIndex = 22;
            label6.Text = "Kullanıcı İşlemleri";
            // 
            // FormKullaniciIslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1182, 653);
            Controls.Add(label6);
            Controls.Add(panel1);
            Controls.Add(button1);
            Name = "FormKullaniciIslemleri";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormKullaniciIslemleri_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            rPanel1.ResumeLayout(false);
            rPanel1.PerformLayout();
            rPanel4.ResumeLayout(false);
            rPanel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvKullanicilar;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private ComboBox cmbRol;
        private Button button1;
        private Panel panel1;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label1;
        private RPanel rPanel4;
        private RPanel rPanel1;
        private RButton rButton1;
        private RButton rButton2;
    }
}