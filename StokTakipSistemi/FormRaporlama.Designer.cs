
namespace StokTakipSistemi
{
    partial class FormRaporlama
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRaporlama));
            cmbRaporTuru = new ComboBox();
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            dgvRapor = new DataGridView();
            lblToplamGiris = new Label();
            lblToplamCikis = new Label();
            button1 = new Button();
            panel1 = new Panel();
            rButton3 = new RButton();
            rButton2 = new RButton();
            rButton1 = new RButton();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbRaporTuru
            // 
            cmbRaporTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaporTuru.FormattingEnabled = true;
            cmbRaporTuru.Location = new Point(312, 58);
            cmbRaporTuru.Name = "cmbRaporTuru";
            cmbRaporTuru.Size = new Size(250, 28);
            cmbRaporTuru.TabIndex = 1;
            cmbRaporTuru.SelectedIndexChanged += cmbRaporTuru_SelectedIndexChanged;
            // 
            // dtBaslangic
            // 
            dtBaslangic.Location = new Point(312, 106);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(250, 27);
            dtBaslangic.TabIndex = 3;
            // 
            // dtBitis
            // 
            dtBitis.Location = new Point(312, 141);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(250, 27);
            dtBitis.TabIndex = 5;
            // 
            // dgvRapor
            // 
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.AllowUserToDeleteRows = false;
            dgvRapor.AllowUserToResizeColumns = false;
            dgvRapor.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SeaGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRapor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.MediumSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRapor.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRapor.EnableHeadersVisualStyles = false;
            dgvRapor.Location = new Point(165, 178);
            dgvRapor.Name = "dgvRapor";
            dgvRapor.RowHeadersVisible = false;
            dgvRapor.RowHeadersWidth = 51;
            dgvRapor.Size = new Size(672, 174);
            dgvRapor.TabIndex = 10;
            // 
            // lblToplamGiris
            // 
            lblToplamGiris.AutoSize = true;
            lblToplamGiris.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamGiris.Location = new Point(207, 355);
            lblToplamGiris.Name = "lblToplamGiris";
            lblToplamGiris.Size = new Size(121, 23);
            lblToplamGiris.TabIndex = 13;
            lblToplamGiris.Text = "Toplam Giriş: 0";
            lblToplamGiris.Visible = false;
            // 
            // lblToplamCikis
            // 
            lblToplamCikis.AutoSize = true;
            lblToplamCikis.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamCikis.Location = new Point(370, 355);
            lblToplamCikis.Name = "lblToplamCikis";
            lblToplamCikis.Size = new Size(121, 23);
            lblToplamCikis.TabIndex = 14;
            lblToplamCikis.Text = "Toplam Giriş: 0";
            lblToplamCikis.Visible = false;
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
            panel1.Controls.Add(rButton3);
            panel1.Controls.Add(rButton2);
            panel1.Controls.Add(rButton1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dgvRapor);
            panel1.Controls.Add(cmbRaporTuru);
            panel1.Controls.Add(lblToplamCikis);
            panel1.Controls.Add(lblToplamGiris);
            panel1.Controls.Add(dtBaslangic);
            panel1.Controls.Add(dtBitis);
            panel1.Location = new Point(100, 155);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 405);
            panel1.TabIndex = 21;
            panel1.Paint += panel1_Paint;
            // 
            // rButton3
            // 
            rButton3.BackColor = Color.SeaGreen;
            rButton3.BorderRadius = 10;
            rButton3.FlatAppearance.BorderSize = 0;
            rButton3.FlatStyle = FlatStyle.Flat;
            rButton3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton3.ForeColor = Color.White;
            rButton3.Location = new Point(629, 108);
            rButton3.Name = "rButton3";
            rButton3.Size = new Size(149, 30);
            rButton3.TabIndex = 21;
            rButton3.Text = "Temizle/Sıfırla";
            rButton3.UseVisualStyleBackColor = false;
            rButton3.Click += btnTemizle_Click;
            // 
            // rButton2
            // 
            rButton2.BackColor = Color.SeaGreen;
            rButton2.BorderRadius = 10;
            rButton2.FlatAppearance.BorderSize = 0;
            rButton2.FlatStyle = FlatStyle.Flat;
            rButton2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton2.ForeColor = Color.White;
            rButton2.Location = new Point(629, 72);
            rButton2.Name = "rButton2";
            rButton2.Size = new Size(149, 30);
            rButton2.TabIndex = 20;
            rButton2.Text = "Rapor Getir";
            rButton2.UseVisualStyleBackColor = false;
            rButton2.Click += btnRaporGetir_Click;
            // 
            // rButton1
            // 
            rButton1.BackColor = Color.SeaGreen;
            rButton1.BorderRadius = 10;
            rButton1.FlatAppearance.BorderSize = 0;
            rButton1.FlatStyle = FlatStyle.Flat;
            rButton1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rButton1.ForeColor = Color.White;
            rButton1.Location = new Point(611, 358);
            rButton1.Name = "rButton1";
            rButton1.Size = new Size(226, 27);
            rButton1.TabIndex = 19;
            rButton1.Text = "Excel'e Aktar";
            rButton1.UseVisualStyleBackColor = false;
            rButton1.Click += btnExcelAktar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(175, 141);
            label3.Name = "label3";
            label3.Size = new Size(86, 23);
            label3.TabIndex = 18;
            label3.Text = "Bitiş Tarihi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(175, 106);
            label2.Name = "label2";
            label2.Size = new Size(131, 23);
            label2.TabIndex = 17;
            label2.Text = "Başlangıç Tarihi ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(202, 61);
            label1.Name = "label1";
            label1.Size = new Size(104, 23);
            label1.TabIndex = 16;
            label1.Text = "Rapor Türü: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(120, 65);
            label5.Name = "label5";
            label5.Size = new Size(220, 35);
            label5.TabIndex = 22;
            label5.Text = "Raporlama Ekranı";
            // 
            // FormRaporlama
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1182, 653);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(button1);
            MinimizeBox = false;
            Name = "FormRaporlama";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormRaporlama_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void lblUyari_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private ComboBox cmbRaporTuru;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private DataGridView dgvRapor;
        private Label lblToplamGiris;
        private Label lblToplamCikis;
        private Button button1;
        private Panel panel1;
        private Label label5;
        private Label label2;
        private Label label1;
        private RButton rButton1;
        private Label label3;
        private RButton rButton2;
        private RButton rButton3;
    }
}