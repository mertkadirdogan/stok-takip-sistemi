

namespace StokTakipSistemi
{
    partial class FormStokIslemleri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormStokIslemleri));
            cmbUrun = new ComboBox();
            label2 = new Label();
            txtMiktar = new TextBox();
            rbGiris = new RadioButton();
            rbCikis = new RadioButton();
            txtAciklama = new TextBox();
            dgvHareketGecmisi = new DataGridView();
            panel1 = new Panel();
            label4 = new Label();
            rButton1 = new RButton();
            label1 = new Label();
            label5 = new Label();
            label3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHareketGecmisi).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbUrun
            // 
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(230, 53);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(206, 28);
            cmbUrun.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(451, 58);
            label2.Name = "label2";
            label2.Size = new Size(0, 23);
            label2.TabIndex = 2;
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(647, 136);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(129, 27);
            txtMiktar.TabIndex = 3;
            // 
            // rbGiris
            // 
            rbGiris.AutoSize = true;
            rbGiris.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbGiris.Location = new Point(584, 77);
            rbGiris.Name = "rbGiris";
            rbGiris.Size = new Size(109, 27);
            rbGiris.TabIndex = 4;
            rbGiris.TabStop = true;
            rbGiris.Text = "Stok Arttır";
            rbGiris.UseVisualStyleBackColor = true;
            // 
            // rbCikis
            // 
            rbCikis.AutoSize = true;
            rbCikis.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbCikis.Location = new Point(699, 77);
            rbCikis.Name = "rbCikis";
            rbCikis.Size = new Size(108, 27);
            rbCikis.TabIndex = 5;
            rbCikis.TabStop = true;
            rbCikis.Text = "Stok Azalt";
            rbCikis.UseVisualStyleBackColor = true;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(231, 110);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(205, 86);
            txtAciklama.TabIndex = 6;
            // 
            // dgvHareketGecmisi
            // 
            dgvHareketGecmisi.AllowUserToAddRows = false;
            dgvHareketGecmisi.AllowUserToDeleteRows = false;
            dgvHareketGecmisi.AllowUserToResizeColumns = false;
            dgvHareketGecmisi.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SeaGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHareketGecmisi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHareketGecmisi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHareketGecmisi.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHareketGecmisi.EnableHeadersVisualStyles = false;
            dgvHareketGecmisi.Location = new Point(150, 234);
            dgvHareketGecmisi.MultiSelect = false;
            dgvHareketGecmisi.Name = "dgvHareketGecmisi";
            dgvHareketGecmisi.RowHeadersVisible = false;
            dgvHareketGecmisi.RowHeadersWidth = 51;
            dgvHareketGecmisi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHareketGecmisi.Size = new Size(700, 162);
            dgvHareketGecmisi.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(rButton1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(cmbUrun);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dgvHareketGecmisi);
            panel1.Controls.Add(txtMiktar);
            panel1.Controls.Add(rbGiris);
            panel1.Controls.Add(txtAciklama);
            panel1.Controls.Add(rbCikis);
            panel1.Location = new Point(100, 155);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 405);
            panel1.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(576, 51);
            label4.Name = "label4";
            label4.Size = new Size(93, 23);
            label4.TabIndex = 14;
            label4.Text = "İşlem Türü:";
            // 
            // rButton1
            // 
            rButton1.BackColor = Color.RoyalBlue;
            rButton1.BorderRadius = 20;
            rButton1.FlatAppearance.BorderSize = 0;
            rButton1.FlatStyle = FlatStyle.Flat;
            rButton1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton1.ForeColor = Color.White;
            rButton1.Location = new Point(647, 179);
            rButton1.Name = "rButton1";
            rButton1.Size = new Size(129, 34);
            rButton1.TabIndex = 13;
            rButton1.Text = "Kaydet";
            rButton1.UseVisualStyleBackColor = false;
            rButton1.Click += btnKaydet_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(576, 136);
            label1.Name = "label1";
            label1.Size = new Size(65, 23);
            label1.TabIndex = 12;
            label1.Text = "Miktar:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(150, 110);
            label5.Name = "label5";
            label5.Size = new Size(88, 23);
            label5.TabIndex = 11;
            label5.Text = "Açıklama: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(120, 65);
            label3.Name = "label3";
            label3.Size = new Size(272, 35);
            label3.TabIndex = 13;
            label3.Text = "Stok Giriş/Çıkış Ekranı";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(245, 247, 251);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(77, 54);
            button1.TabIndex = 19;
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnAnaMenu_Click;
            // 
            // FormStokIslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1182, 653);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            Name = "FormStokIslemleri";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormStokIslemleri_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHareketGecmisi).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbUrun;
        private Label label2;
        private TextBox txtMiktar;
        private RadioButton rbGiris;
        private RadioButton rbCikis;
        private TextBox txtAciklama;
        private DataGridView dgvHareketGecmisi;
        private Panel panel1;
        private Label label5;
        private Label label3;
        private Label label1;
        private RButton rButton1;
        private Label label4;
        private Button button1;
    }
}