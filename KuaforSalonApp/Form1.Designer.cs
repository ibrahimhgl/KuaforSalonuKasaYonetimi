namespace KuaforSalonApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboBoxUsta = new System.Windows.Forms.ComboBox();
            this.comboBoxIslemTipi = new System.Windows.Forms.ComboBox();
            this.textBoxAciklama = new System.Windows.Forms.TextBox();
            this.textBoxTutar = new System.Windows.Forms.TextBox();
            this.buttonIslemEkle = new System.Windows.Forms.Button();
            this.dataGridViewIslemler = new System.Windows.Forms.DataGridView();
            this.labelRapor = new System.Windows.Forms.Label();
            this.textBoxUstaAd = new System.Windows.Forms.TextBox();
            this.comboBoxRol = new System.Windows.Forms.ComboBox();
            this.buttonUstaEkle = new System.Windows.Forms.Button();
            this.textBoxPosTutar = new System.Windows.Forms.TextBox();
            this.textBoxPosAciklama = new System.Windows.Forms.TextBox();
            this.buttonPosEkle = new System.Windows.Forms.Button();
            this.buttonIslemSil = new System.Windows.Forms.Button();
            this.buttonUstaSil = new System.Windows.Forms.Button();
            this.comboBoxUstalarSil = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dateTimePickerTarih = new System.Windows.Forms.DateTimePicker();
            this.buttonTarihFiltrele = new System.Windows.Forms.Button();
            this.buttonBugun = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIslemler)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxUsta
            // 
            this.comboBoxUsta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUsta.Location = new System.Drawing.Point(12, 32);
            this.comboBoxUsta.Name = "comboBoxUsta";
            this.comboBoxUsta.Size = new System.Drawing.Size(169, 24);
            this.comboBoxUsta.TabIndex = 0;
            // 
            // comboBoxIslemTipi
            // 
            this.comboBoxIslemTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxIslemTipi.Location = new System.Drawing.Point(187, 32);
            this.comboBoxIslemTipi.Name = "comboBoxIslemTipi";
            this.comboBoxIslemTipi.Size = new System.Drawing.Size(169, 24);
            this.comboBoxIslemTipi.TabIndex = 1;
            // 
            // textBoxAciklama
            // 
            this.textBoxAciklama.Location = new System.Drawing.Point(362, 32);
            this.textBoxAciklama.Name = "textBoxAciklama";
            this.textBoxAciklama.Size = new System.Drawing.Size(169, 22);
            this.textBoxAciklama.TabIndex = 2;
            // 
            // textBoxTutar
            // 
            this.textBoxTutar.Location = new System.Drawing.Point(537, 32);
            this.textBoxTutar.Name = "textBoxTutar";
            this.textBoxTutar.Size = new System.Drawing.Size(169, 22);
            this.textBoxTutar.TabIndex = 3;
            // 
            // buttonIslemEkle
            // 
            this.buttonIslemEkle.Location = new System.Drawing.Point(712, 32);
            this.buttonIslemEkle.Name = "buttonIslemEkle";
            this.buttonIslemEkle.Size = new System.Drawing.Size(101, 23);
            this.buttonIslemEkle.TabIndex = 4;
            this.buttonIslemEkle.Text = "İşlem Ekle";
            this.buttonIslemEkle.UseVisualStyleBackColor = true;
            this.buttonIslemEkle.Click += new System.EventHandler(this.buttonIslemEkle_Click);
            // 
            // dataGridViewIslemler
            // 
            this.dataGridViewIslemler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewIslemler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewIslemler.ColumnHeadersHeight = 29;
            this.dataGridViewIslemler.Location = new System.Drawing.Point(12, 154);
            this.dataGridViewIslemler.MultiSelect = false;
            this.dataGridViewIslemler.Name = "dataGridViewIslemler";
            this.dataGridViewIslemler.ReadOnly = true;
            this.dataGridViewIslemler.RowHeadersWidth = 51;
            this.dataGridViewIslemler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewIslemler.Size = new System.Drawing.Size(957, 492);
            this.dataGridViewIslemler.TabIndex = 5;
            // 
            // labelRapor
            // 
            this.labelRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRapor.BackColor = System.Drawing.Color.LightGray;
            this.labelRapor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelRapor.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelRapor.Location = new System.Drawing.Point(975, 154);
            this.labelRapor.Name = "labelRapor";
            this.labelRapor.Size = new System.Drawing.Size(317, 290);
            this.labelRapor.TabIndex = 6;
            this.labelRapor.Text = "Rapor yükleniyor...";
            // 
            // textBoxUstaAd
            // 
            this.textBoxUstaAd.Location = new System.Drawing.Point(505, 94);
            this.textBoxUstaAd.Name = "textBoxUstaAd";
            this.textBoxUstaAd.Size = new System.Drawing.Size(169, 22);
            this.textBoxUstaAd.TabIndex = 7;
            // 
            // comboBoxRol
            // 
            this.comboBoxRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRol.Location = new System.Drawing.Point(680, 94);
            this.comboBoxRol.Name = "comboBoxRol";
            this.comboBoxRol.Size = new System.Drawing.Size(169, 24);
            this.comboBoxRol.TabIndex = 8;
            // 
            // buttonUstaEkle
            // 
            this.buttonUstaEkle.Location = new System.Drawing.Point(855, 94);
            this.buttonUstaEkle.Name = "buttonUstaEkle";
            this.buttonUstaEkle.Size = new System.Drawing.Size(101, 23);
            this.buttonUstaEkle.TabIndex = 9;
            this.buttonUstaEkle.Text = "Usta Ekle";
            this.buttonUstaEkle.UseVisualStyleBackColor = true;
            this.buttonUstaEkle.Click += new System.EventHandler(this.buttonUstaEkle_Click);
            // 
            // textBoxPosTutar
            // 
            this.textBoxPosTutar.Location = new System.Drawing.Point(819, 32);
            this.textBoxPosTutar.Name = "textBoxPosTutar";
            this.textBoxPosTutar.Size = new System.Drawing.Size(150, 22);
            this.textBoxPosTutar.TabIndex = 10;
            // 
            // textBoxPosAciklama
            // 
            this.textBoxPosAciklama.Location = new System.Drawing.Point(975, 32);
            this.textBoxPosAciklama.Name = "textBoxPosAciklama";
            this.textBoxPosAciklama.Size = new System.Drawing.Size(161, 22);
            this.textBoxPosAciklama.TabIndex = 11;
            // 
            // buttonPosEkle
            // 
            this.buttonPosEkle.Location = new System.Drawing.Point(1142, 33);
            this.buttonPosEkle.Name = "buttonPosEkle";
            this.buttonPosEkle.Size = new System.Drawing.Size(75, 23);
            this.buttonPosEkle.TabIndex = 12;
            this.buttonPosEkle.Text = "POS Ekle";
            this.buttonPosEkle.UseVisualStyleBackColor = true;
            this.buttonPosEkle.Click += new System.EventHandler(this.buttonPosEkle_Click);
            // 
            // buttonIslemSil
            // 
            this.buttonIslemSil.BackColor = System.Drawing.Color.IndianRed;
            this.buttonIslemSil.ForeColor = System.Drawing.Color.White;
            this.buttonIslemSil.Location = new System.Drawing.Point(305, 96);
            this.buttonIslemSil.Name = "buttonIslemSil";
            this.buttonIslemSil.Size = new System.Drawing.Size(120, 23);
            this.buttonIslemSil.TabIndex = 13;
            this.buttonIslemSil.Text = "Seçili İşlemi Sil";
            this.buttonIslemSil.UseVisualStyleBackColor = false;
            this.buttonIslemSil.Click += new System.EventHandler(this.buttonIslemSil_Click);
            // 
            // buttonUstaSil
            // 
            this.buttonUstaSil.BackColor = System.Drawing.Color.IndianRed;
            this.buttonUstaSil.ForeColor = System.Drawing.Color.White;
            this.buttonUstaSil.Location = new System.Drawing.Point(855, 124);
            this.buttonUstaSil.Name = "buttonUstaSil";
            this.buttonUstaSil.Size = new System.Drawing.Size(101, 23);
            this.buttonUstaSil.TabIndex = 14;
            this.buttonUstaSil.Text = "Usta Sil";
            this.buttonUstaSil.UseVisualStyleBackColor = false;
            this.buttonUstaSil.Click += new System.EventHandler(this.buttonUstaSil_Click);
            // 
            // comboBoxUstalarSil
            // 
            this.comboBoxUstalarSil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUstalarSil.Location = new System.Drawing.Point(505, 124);
            this.comboBoxUstalarSil.Name = "comboBoxUstalarSil";
            this.comboBoxUstalarSil.Size = new System.Drawing.Size(344, 24);
            this.comboBoxUstalarSil.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "İşlemi Yapan";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(187, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "İşlem Tipi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(362, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Açıklama";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(537, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "Tutar";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(819, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 16);
            this.label5.TabIndex = 20;
            this.label5.Text = "POS Tutar";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(975, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 16);
            this.label6.TabIndex = 21;
            this.label6.Text = "POS Açıklama";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(505, 74);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 16);
            this.label7.TabIndex = 22;
            this.label7.Text = "Usta Adı:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(680, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(31, 16);
            this.label8.TabIndex = 23;
            this.label8.Text = "Rol:";
            // 
            // dateTimePickerTarih
            // 
            this.dateTimePickerTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTarih.Location = new System.Drawing.Point(17, 94);
            this.dateTimePickerTarih.Name = "dateTimePickerTarih";
            this.dateTimePickerTarih.Size = new System.Drawing.Size(120, 22);
            this.dateTimePickerTarih.TabIndex = 24;
            // 
            // buttonTarihFiltrele
            // 
            this.buttonTarihFiltrele.Location = new System.Drawing.Point(143, 94);
            this.buttonTarihFiltrele.Name = "buttonTarihFiltrele";
            this.buttonTarihFiltrele.Size = new System.Drawing.Size(75, 23);
            this.buttonTarihFiltrele.TabIndex = 25;
            this.buttonTarihFiltrele.Text = "Filtrele";
            this.buttonTarihFiltrele.UseVisualStyleBackColor = true;
            this.buttonTarihFiltrele.Click += new System.EventHandler(this.buttonTarihFiltrele_Click);
            // 
            // buttonBugun
            // 
            this.buttonBugun.Location = new System.Drawing.Point(224, 94);
            this.buttonBugun.Name = "buttonBugun";
            this.buttonBugun.Size = new System.Drawing.Size(60, 23);
            this.buttonBugun.TabIndex = 26;
            this.buttonBugun.Text = "Bugün";
            this.buttonBugun.UseVisualStyleBackColor = true;
            this.buttonBugun.Click += new System.EventHandler(this.buttonBugun_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 74);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 16);
            this.label9.TabIndex = 27;
            this.label9.Text = "Tarih Seçiniz:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1107, 511);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(51, 16);
            this.label10.TabIndex = 28;
            this.label10.Text = "label10";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1304, 657);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.buttonBugun);
            this.Controls.Add(this.buttonTarihFiltrele);
            this.Controls.Add(this.dateTimePickerTarih);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxUstalarSil);
            this.Controls.Add(this.buttonUstaSil);
            this.Controls.Add(this.buttonIslemSil);
            this.Controls.Add(this.buttonPosEkle);
            this.Controls.Add(this.textBoxPosAciklama);
            this.Controls.Add(this.textBoxPosTutar);
            this.Controls.Add(this.buttonUstaEkle);
            this.Controls.Add(this.comboBoxRol);
            this.Controls.Add(this.textBoxUstaAd);
            this.Controls.Add(this.labelRapor);
            this.Controls.Add(this.dataGridViewIslemler);
            this.Controls.Add(this.buttonIslemEkle);
            this.Controls.Add(this.textBoxTutar);
            this.Controls.Add(this.textBoxAciklama);
            this.Controls.Add(this.comboBoxIslemTipi);
            this.Controls.Add(this.comboBoxUsta);
            this.Name = "Form1";
            this.Text = "Kuaför Salon Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIslemler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ComboBox comboBoxUsta;
        private System.Windows.Forms.ComboBox comboBoxIslemTipi;
        private System.Windows.Forms.TextBox textBoxAciklama;
        private System.Windows.Forms.TextBox textBoxTutar;
        private System.Windows.Forms.Button buttonIslemEkle;
        private System.Windows.Forms.DataGridView dataGridViewIslemler;
        private System.Windows.Forms.Label labelRapor;
        private System.Windows.Forms.TextBox textBoxUstaAd;
        private System.Windows.Forms.ComboBox comboBoxRol;
        private System.Windows.Forms.Button buttonUstaEkle;
        private System.Windows.Forms.TextBox textBoxPosTutar;
        private System.Windows.Forms.TextBox textBoxPosAciklama;
        private System.Windows.Forms.Button buttonPosEkle;
        private System.Windows.Forms.Button buttonIslemSil;
        private System.Windows.Forms.Button buttonUstaSil;
        private System.Windows.Forms.ComboBox comboBoxUstalarSil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePickerTarih;
        private System.Windows.Forms.Button buttonTarihFiltrele;
        private System.Windows.Forms.Button buttonBugun;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
    }
}