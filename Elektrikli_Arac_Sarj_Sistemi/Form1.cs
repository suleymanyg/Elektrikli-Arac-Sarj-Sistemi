#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Elektrikli_Arac_siniflar;

namespace Elektrikli_Arac_Sarj_Sistemi
{
    public partial class Form1 : Form
    {
        private readonly List<ElektrikliArac> aracListesi = new List<ElektrikliArac>();
        private readonly List<SarjUnitesi> uniteListesi = new List<SarjUnitesi>();
        private readonly List<SarjIslemi> islemListesi = new List<SarjIslemi>();

        // Şarj animasyonu için
        private readonly System.Windows.Forms.Timer sarjZamanlayici = new System.Windows.Forms.Timer();
        private SarjIslemi bekleyenIslem = null;

        // Ayarlar ekranından değiştirilebilir
        private decimal varsayilanFiyat = 8.50m;

        public Form1()
        {
            InitializeComponent();

            // AC ünite en fazla 22 kW, DC ünite en fazla 350 kW olabilir
            nudMaksGuc.Maximum = 350;

            cmbUniteTuru.SelectedIndex = 0;
            nudFiyat.Value = varsayilanFiyat;

            sarjZamanlayici.Interval = 30;
            sarjZamanlayici.Tick += SarjZamanlayici_Tick;

            btnAracEkle.Click += AracEkle_Click;
            btnUniteEkle.Click += UniteEkle_Click;
            btnSarjBaslat.Click += SarjBaslat_Click;
            btnAraclar.Click += Araclar_Click;
            btnGecmis.Click += Gecmis_Click;
            btnAyarlar.Click += Ayarlar_Click;
        }

        // --- 1. ARAÇ EKLE ---
        private void AracEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string plaka = txtPlaka.Text.Trim();
                string model = txtMarka.Text.Trim();
                double kapasite = (double)nudBatarya.Value;

                if (string.IsNullOrEmpty(plaka) || string.IsNullOrEmpty(model))
                {
                    MessageBox.Show("Plaka ve Marka / Model boş bırakılamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (aracListesi.Any(a => a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Bu plaka zaten kayıtlı!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ElektrikliArac yeniArac = new ElektrikliArac(plaka, model, kapasite);
                aracListesi.Add(yeniArac);
                GuncelleAracSecimleri();

                MessageBox.Show(yeniArac.Plaka + " başarıyla kaydedildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPlaka.Clear();
                txtMarka.Clear();
                nudBatarya.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Kural Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 2. ÜNİTE EKLE ---
        private void UniteEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string uniteNo = txtUniteNo.Text.Trim();
                string uniteTuru = cmbUniteTuru.SelectedItem == null
                    ? string.Empty
                    : cmbUniteTuru.SelectedItem.ToString();
                double maxGuc = (double)nudMaksGuc.Value;

                if (string.IsNullOrEmpty(uniteNo) || string.IsNullOrEmpty(uniteTuru))
                {
                    MessageBox.Show("Ünite No ve Ünite Türü boş bırakılamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (uniteListesi.Any(u => u.UniteNo.Equals(uniteNo, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Bu ünite zaten mevcut!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Taban sınıf türünde referans: çok biçimlilik
                SarjUnitesi yeniUnite;
                if (uniteTuru.StartsWith("DC", StringComparison.OrdinalIgnoreCase))
                    yeniUnite = new DCSarjUnitesi(uniteNo, maxGuc);
                else
                    yeniUnite = new ACSarjUnitesi(uniteNo, maxGuc);

                uniteListesi.Add(yeniUnite);
                GuncelleUniteSecimleri();

                MessageBox.Show(yeniUnite.UniteNo + " başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtUniteNo.Clear();
                cmbUniteTuru.SelectedIndex = 0;
                nudMaksGuc.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Kural Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 3. ŞARJ İŞLEMİNİ BAŞLAT ---
        private void SarjBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbArac.SelectedItem == null || cmbUnite.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen araç ve ünite seçiniz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ElektrikliArac arac = (ElektrikliArac)cmbArac.SelectedItem;
                SarjUnitesi unite = (SarjUnitesi)cmbUnite.SelectedItem;
                int sure = (int)nudSure.Value;
                double birimFiyat = (double)nudFiyat.Value;

                // Kurallar (süre > 0, fiyat > 0 vb.) sınıf içinde kontrol edilir
                bekleyenIslem = new SarjIslemi(arac, unite, sure, birimFiyat);

                lblTuketim.Text = "0.0 kWh";
                lblUcret.Text = "₺0,00";
                prgSarj.Value = 0;
                lblYuzde.Text = "%0";
                btnSarjBaslat.Enabled = false;
                sarjZamanlayici.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplama Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Şarj ilerleme çubuğunu doldurur, bitince sonucu gösterip kaydeder
        private void SarjZamanlayici_Tick(object sender, EventArgs e)
        {
            if (prgSarj.Value < 100)
            {
                prgSarj.Value += 1;
                lblYuzde.Text = "%" + prgSarj.Value;
                return;
            }

            sarjZamanlayici.Stop();
            btnSarjBaslat.Enabled = true;

            if (bekleyenIslem == null)
                return;

            lblTuketim.Text = bekleyenIslem.TuketilenEnerji.ToString("F1") + " kWh";
            lblUcret.Text = "₺" + bekleyenIslem.ToplamUcret.ToString("F2");

            // İşlem tamamlanınca şarj geçmişine otomatik kaydedilir
            islemListesi.Add(bekleyenIslem);
            bekleyenIslem = null;

            MessageBox.Show("Şarj tamamlandı ve kaydedildi.\n\nToplam işlem: " + islemListesi.Count +
                "\nToplam enerji: " + Rapor.ToplamEnerji(islemListesi).ToString("F1") + " kWh" +
                "\nToplam gelir: ₺" + Rapor.ToplamGelir(islemListesi).ToString("F2"),
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- 4. ARAÇLAR: kayıtlı araç ve üniteleri listeler ---
        private void Araclar_Click(object sender, EventArgs e)
        {
            if (aracListesi.Count == 0 && uniteListesi.Count == 0)
            {
                MessageBox.Show("Henüz kayıtlı araç veya ünite yok.", "Araçlar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Hepsi IBilgilendirilebilir olduğu için BilgiGetir() ile ortak listelenir
            var satirlar = new List<string[]>();
            foreach (IBilgilendirilebilir arac in aracListesi)
                satirlar.Add(new[] { "Araç", arac.BilgiGetir() });
            foreach (IBilgilendirilebilir unite in uniteListesi)
                satirlar.Add(new[] { "Şarj Ünitesi", unite.BilgiGetir() });

            string alt = "Toplam: " + aracListesi.Count + " araç, " + uniteListesi.Count + " ünite";

            using (var form = new ListeFormu("Kayıtlı Araçlar ve Üniteler",
                new[] { "Tür", "Bilgi" }, satirlar, alt))
            {
                form.ShowDialog(this);
            }
        }

        // --- 5. ŞARJ GEÇMİŞİ: tablo olarak gösterir ---
        private void Gecmis_Click(object sender, EventArgs e)
        {
            if (islemListesi.Count == 0)
            {
                MessageBox.Show("Henüz kayıtlı bir şarj işlemi yok.", "Şarj Geçmişi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var satirlar = islemListesi.Select(i => new[]
            {
                i.IslemTarihi.ToString("dd.MM.yyyy HH:mm"),
                i.Arac.Plaka,
                i.Unite.UniteNo,
                i.SarjSuresi + " dk",
                i.TuketilenEnerji.ToString("F1") + " kWh",
                "₺" + i.ToplamUcret.ToString("F2")
            }).ToList();

            string alt = "Toplam: " + islemListesi.Count + " işlem | " +
                Rapor.ToplamEnerji(islemListesi).ToString("F1") + " kWh | ₺" +
                Rapor.ToplamGelir(islemListesi).ToString("F2");

            using (var form = new ListeFormu("Şarj Geçmişi",
                new[] { "Tarih", "Plaka", "Ünite", "Süre", "Tüketim", "Ücret" }, satirlar, alt))
            {
                form.ShowDialog(this);
            }
        }

        // --- 6. AYARLAR: varsayılan fiyat ve kayıtları temizleme ---
        private void Ayarlar_Click(object sender, EventArgs e)
        {
            if (sarjZamanlayici.Enabled)
            {
                MessageBox.Show("Şarj işlemi sürerken ayarlar değiştirilemez.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new AyarlarFormu(varsayilanFiyat))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                varsayilanFiyat = form.VarsayilanFiyat;
                nudFiyat.Value = varsayilanFiyat;

                if (form.KayitlarTemizlensin)
                    TumKayitlariTemizle();
            }
        }

        private void TumKayitlariTemizle()
        {
            aracListesi.Clear();
            uniteListesi.Clear();
            islemListesi.Clear();
            bekleyenIslem = null;

            GuncelleAracSecimleri();
            GuncelleUniteSecimleri();

            prgSarj.Value = 0;
            lblYuzde.Text = "%0";
            lblTuketim.Text = "0.0 kWh";
            lblUcret.Text = "₺0,00";
        }

        // --- LİSTE GÜNCELLEME ---
        private void GuncelleAracSecimleri()
        {
            cmbArac.DataSource = null;
            if (aracListesi.Count > 0)
                cmbArac.DataSource = aracListesi.ToList();
        }

        private void GuncelleUniteSecimleri()
        {
            cmbUnite.DataSource = null;
            if (uniteListesi.Count > 0)
                cmbUnite.DataSource = uniteListesi.ToList();
        }
    }
}