using System;
using System.Data;
using System.Windows.Forms;

namespace KuaforSalonApp
{
    public partial class Form1 : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        private DateTime secilenTarih = DateTime.Today; // Varsayılan bugün

        public Form1()
        {
            InitializeComponent();
            FormLoadSetup();
        }

        private void FormLoadSetup()
        {
            // İşlem tipi ComboBox
            comboBoxIslemTipi.Items.Add("Gelir");
            comboBoxIslemTipi.Items.Add("Gider");
            comboBoxIslemTipi.SelectedIndex = 0;

            // Rol ComboBox (Usta ekleme için)
            comboBoxRol.Items.Add("Patron");
            comboBoxRol.Items.Add("Çalışan");
            comboBoxRol.SelectedIndex = 1;

            // Tarih picker'ı bugüne ayarla
            dateTimePickerTarih.Value = DateTime.Today;

            LoadUstalar();
            LoadIslemler();
            UpdateRapor();
        }

        // Ustaları ComboBox'a yükle
        private void LoadUstalar()
        {
            DataTable dt = db.GetUstalar();

            // İşlem yapan ComboBox
            comboBoxUsta.DataSource = dt.Copy();
            comboBoxUsta.DisplayMember = "Ad";
            comboBoxUsta.ValueMember = "Id";

            // Usta silme ComboBox
            comboBoxUstalarSil.DataSource = dt.Copy();
            comboBoxUstalarSil.DisplayMember = "Ad";
            comboBoxUstalarSil.ValueMember = "Id";
        }

        // Günlük işlemleri DataGridView'e yükle
        private void LoadIslemler()
        {
            dataGridViewIslemler.DataSource = db.GetTumIslemler(secilenTarih);

            // Sütun başlıklarını düzenle
            if (dataGridViewIslemler.Columns.Count > 0)
            {
                dataGridViewIslemler.Columns["Id"].HeaderText = "ID";
                dataGridViewIslemler.Columns["UstaAd"].HeaderText = "İşlemi Yapan";
                dataGridViewIslemler.Columns["IslemTipi"].HeaderText = "İşlem Tipi";
                dataGridViewIslemler.Columns["Aciklama"].HeaderText = "Açıklama";
                dataGridViewIslemler.Columns["Tutar"].HeaderText = "Tutar";
                dataGridViewIslemler.Columns["Tarih"].HeaderText = "Tarih";
                dataGridViewIslemler.Columns["TabloAdi"].HeaderText = "Tablo";

                // ID ve Tablo sütunlarını gizle
                dataGridViewIslemler.Columns["Id"].Visible = false;
                dataGridViewIslemler.Columns["TabloAdi"].Visible = false;
            }
        }

        // İşlem ekleme
        private void buttonIslemEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxUsta.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen usta seçin!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxAciklama.Text))
                {
                    MessageBox.Show("Lütfen açıklama girin!");
                    return;
                }

                if (!decimal.TryParse(textBoxTutar.Text, out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Geçerli bir tutar girin!");
                    return;
                }

                int ustaId = (int)comboBoxUsta.SelectedValue;
                string islemTipi = comboBoxIslemTipi.SelectedItem.ToString();
                string aciklama = textBoxAciklama.Text.Trim();

                if (islemTipi == "Gider")
                {
                    db.AddGider(aciklama, tutar);
                }
                else
                {
                    db.AddIslem(ustaId, islemTipi, aciklama, tutar);
                }

                LoadIslemler();
                UpdateRapor();

                // Form temizle
                textBoxAciklama.Clear();
                textBoxTutar.Clear();

                MessageBox.Show("İşlem başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Usta ekleme
        private void buttonUstaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = textBoxUstaAd.Text.Trim();
                if (string.IsNullOrEmpty(ad))
                {
                    MessageBox.Show("Lütfen usta adını girin!");
                    return;
                }

                bool isPatron = comboBoxRol.SelectedItem.ToString() == "Patron";
                db.AddUsta(ad, isPatron);

                LoadUstalar();
                textBoxUstaAd.Clear();
                MessageBox.Show("Usta başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Usta silme
        private void buttonUstaSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxUstalarSil.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen silinecek ustayı seçin!");
                    return;
                }

                string ustaAd = comboBoxUstalarSil.Text;
                DialogResult result = MessageBox.Show($"{ustaAd} ustasını silmek istediğinizden emin misiniz?\n\nBu usta ile ilgili tüm işlemler silinecek!",
                                                    "Usta Silme Onayı",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int ustaId = (int)comboBoxUstalarSil.SelectedValue;
                    db.DeleteUsta(ustaId);

                    LoadUstalar();
                    LoadIslemler();
                    UpdateRapor();

                    MessageBox.Show("Usta ve ilgili işlemler başarıyla silindi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // İşlem silme
        private void buttonIslemSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewIslemler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek işlemi seçin!");
                    return;
                }

                DataGridViewRow selectedRow = dataGridViewIslemler.SelectedRows[0];
                int islemId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                string aciklama = selectedRow.Cells["Aciklama"].Value.ToString();
                decimal tutar = Convert.ToDecimal(selectedRow.Cells["Tutar"].Value);
                string tabloAdi = selectedRow.Cells["TabloAdi"].Value.ToString();

                DialogResult result = MessageBox.Show($"Bu işlemi silmek istediğinizden emin misiniz?\n\nAçıklama: {aciklama}\nTutar: {tutar:C}",
                                                    "İşlem Silme Onayı",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Silme işlemini veritabanına kaydet (audit log)
                    string silenKisi = Environment.UserName; // Windows kullanıcı adı
                    db.DeleteIslemByTable(islemId, silenKisi, aciklama, tutar, tabloAdi);

                    LoadIslemler();
                    UpdateRapor();

                    MessageBox.Show("İşlem başarıyla silindi ve kayıt altına alındı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // POS ekleme
        private void buttonPosEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(textBoxPosTutar.Text, out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Geçerli bir tutar giriniz!");
                    return;
                }

                string aciklama = textBoxPosAciklama.Text.Trim();
                if (string.IsNullOrEmpty(aciklama))
                {
                    aciklama = "POS Transfer";
                }

                db.AddPos(tutar, aciklama);

                LoadIslemler();
                UpdateRapor();

                textBoxPosTutar.Clear();
                textBoxPosAciklama.Clear();

                MessageBox.Show("POS işlemi kaydedildi ve kasa güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Rapor güncelleme
        private void UpdateRapor()
        {
            try
            {
                decimal toplamGelir = db.GetToplamGelir(secilenTarih);
                decimal toplamGider = db.GetToplamGider(secilenTarih);
                decimal patronKazanci = db.GetPatronKazanci(secilenTarih);
                decimal calisanKazanci = db.GetCalisanKazanci(secilenTarih);
                decimal posTransfer = db.GetPosTransfer(secilenTarih);
                decimal oncekiKasa = db.GetOncekiKasa(secilenTarih);
                decimal kasadakiPara = oncekiKasa + toplamGelir - toplamGider - posTransfer;

                // Kişisel kazanç raporu al
                DataTable kisiselRapor = db.GetKisiselKazancRaporu(secilenTarih);

                string raporText = $"=== {secilenTarih.ToShortDateString()} RAPORU ===\n\n";
                raporText += "=== KİŞİSEL KAZANÇLAR ===\n";

                decimal toplamPatronKazanci = 0;
                decimal toplamCalisanKazanci = 0;

                foreach (DataRow row in kisiselRapor.Rows)
                {
                    string ad = row["UstaAd"].ToString();
                    string rol = row["Rol"].ToString();
                    decimal gelir = Convert.ToDecimal(row["ToplamGelir"]);
                    decimal kazanc = Convert.ToDecimal(row["NetKazanc"]);
                    bool isPatron = Convert.ToBoolean(row["IsPatron"]);

                    raporText += $"{ad} ({rol}):\n";
                    raporText += $"  Gelir: {gelir:C} - Kazanç: {kazanc:C}\n";

                    if (isPatron)
                        toplamPatronKazanci += kazanc;
                    else
                        toplamCalisanKazanci += kazanc;
                }

                // Çalışanların kazancından patrona giden %50'yi patronlara ekle
                decimal calisanlarToplamGelir = 0;
                foreach (DataRow row in kisiselRapor.Rows)
                {
                    if (!Convert.ToBoolean(row["IsPatron"]))
                        calisanlarToplamGelir += Convert.ToDecimal(row["ToplamGelir"]);
                }
                decimal patronaEkKazanc = calisanlarToplamGelir * 0.5m;

                raporText += "\n=== GENEL ÖZET ===\n";
                raporText += $"Toplam Gelir: {toplamGelir:C}\n";
                raporText += $"Toplam Gider: {toplamGider:C}\n";
                raporText += $"Patron Net Kazancı: {(toplamPatronKazanci + patronaEkKazanc):C}\n";
                raporText += $"Çalışanlar Net Kazancı: {toplamCalisanKazanci:C}\n";
                raporText += $"POS Transfer: {posTransfer:C}\n";
                raporText += $"Önceki Kasa: {oncekiKasa:C}\n";
                raporText += $"Kasadaki Para: {kasadakiPara:C}\n";
                raporText += $"Net Kar: {(toplamGelir - toplamGider):C}";

                labelRapor.Text = raporText;
            }
            catch (Exception ex)
            {
                labelRapor.Text = "Rapor yüklenirken hata oluştu: " + ex.Message;
            }
        }

        // Tarih filtreleme
        private void buttonTarihFiltrele_Click(object sender, EventArgs e)
        {
            secilenTarih = dateTimePickerTarih.Value.Date;
            LoadIslemler();
            UpdateRapor();
        }

        // Bugüne dön
        private void buttonBugun_Click(object sender, EventArgs e)
        {
            secilenTarih = DateTime.Today;
            dateTimePickerTarih.Value = DateTime.Today;
            LoadIslemler();
            UpdateRapor();
        }
    }
}