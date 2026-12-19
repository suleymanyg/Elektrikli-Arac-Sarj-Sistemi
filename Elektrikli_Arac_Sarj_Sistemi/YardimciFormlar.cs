#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Elektrikli_Arac_Sarj_Sistemi
{
    /// <summary>
    /// Kayıtları tablo olarak gösteren salt okunur form.
    /// Araçlar ve Şarj Geçmişi ekranlarında ortak kullanılır.
    /// </summary>
    public class ListeFormu : Form
    {
        private static readonly Color Koyu = Color.FromArgb(15, 23, 42);
        private static readonly Color Kart = Color.FromArgb(30, 41, 59);

        public ListeFormu(string baslik, string[] kolonlar,
            IEnumerable<string[]> satirlar, string altBilgi)
        {
            Text = baslik;
            ClientSize = new Size(760, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Koyu;

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Koyu,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(51, 65, 85)
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = Kart;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Kart;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            foreach (string kolon in kolonlar)
                grid.Columns.Add(kolon, kolon);

            foreach (string[] satir in satirlar)
                grid.Rows.Add(satir);

            var lblAlt = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Text = altBilgi,
                ForeColor = Color.White,
                BackColor = Koyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            Controls.Add(grid);
            Controls.Add(lblAlt);
        }
    }

    /// <summary>
    /// Varsayılan birim fiyatı ayarlayan ve kayıtları temizleyebilen küçük ayar formu.
    /// </summary>
    public class AyarlarFormu : Form
    {
        private readonly NumericUpDown nudVarsayilanFiyat = new NumericUpDown();

        public decimal VarsayilanFiyat => nudVarsayilanFiyat.Value;
        public bool KayitlarTemizlensin { get; private set; }

        public AyarlarFormu(decimal mevcutFiyat)
        {
            Text = "Ayarlar";
            ClientSize = new Size(420, 230);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(30, 41, 59);

            var lblFiyat = new Label
            {
                Text = "Varsayılan birim fiyat (TL/kWh):",
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 25)
            };

            nudVarsayilanFiyat.DecimalPlaces = 2;
            nudVarsayilanFiyat.Minimum = 0;
            nudVarsayilanFiyat.Maximum = 100;
            nudVarsayilanFiyat.Value = mevcutFiyat;
            nudVarsayilanFiyat.Location = new Point(20, 55);
            nudVarsayilanFiyat.Size = new Size(160, 27);
            nudVarsayilanFiyat.BackColor = Color.FromArgb(15, 23, 42);
            nudVarsayilanFiyat.ForeColor = Color.White;

            var btnKaydet = YeniButon("Kaydet", Color.FromArgb(0, 170, 90),
                new Point(20, 110), new Size(170, 38));
            btnKaydet.Click += (s, e) => { DialogResult = DialogResult.OK; };

            var btnIptal = YeniButon("Vazgeç", Color.FromArgb(71, 85, 105),
                new Point(210, 110), new Size(170, 38));
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; };

            var btnTemizle = YeniButon("Tüm kayıtları temizle", Color.FromArgb(220, 53, 69),
                new Point(20, 165), new Size(360, 38));
            btnTemizle.Click += (s, e) =>
            {
                DialogResult onay = MessageBox.Show(
                    "Kayıtlı tüm araç, ünite ve şarj geçmişi silinecek. Emin misiniz?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    KayitlarTemizlensin = true;
                    DialogResult = DialogResult.OK;
                }
            };

            Controls.Add(lblFiyat);
            Controls.Add(nudVarsayilanFiyat);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            Controls.Add(btnTemizle);
        }

        private static Button YeniButon(string metin, Color renk, Point yer, Size boyut)
        {
            var buton = new Button
            {
                Text = metin,
                Location = yer,
                Size = boyut,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            buton.FlatAppearance.BorderSize = 0;
            return buton;
        }
    }
}