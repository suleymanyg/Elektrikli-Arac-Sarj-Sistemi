using System;

namespace Elektrikli_Arac_siniflar
{
    public class SarjIslemi : IBilgilendirilebilir, IUcretlendirilebilir
    {
        private ElektrikliArac _arac;
        private SarjUnitesi _unite;
        private int _sarjSuresi;
        private double _birimFiyat;
        private double _tuketilenEnerji;
        private double _toplamUcret;
        private readonly DateTime _islemTarihi;

        public ElektrikliArac Arac
        {
            get { return _arac; }
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value), "Araç seçilmelidir.");
                _arac = value;
            }
        }

        public SarjUnitesi Unite
        {
            get { return _unite; }
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value), "Ünite seçilmelidir.");
                _unite = value;
            }
        }

        public int SarjSuresi
        {
            get { return _sarjSuresi; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Şarj süresi 0'dan büyük olmalıdır.");
                _sarjSuresi = value;
            }
        }

        public double BirimFiyat
        {
            get { return _birimFiyat; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Birim fiyat 0'dan büyük olmalıdır.");
                _birimFiyat = value;
            }
        }

        public double TuketilenEnerji => _tuketilenEnerji;
        public double ToplamUcret => _toplamUcret;
        public DateTime IslemTarihi => _islemTarihi;

        public SarjIslemi(ElektrikliArac arac, SarjUnitesi unite, int sarjSuresi, double birimFiyat)
        {
            Arac = arac;
            Unite = unite;
            SarjSuresi = sarjSuresi;
            BirimFiyat = birimFiyat;
            _islemTarihi = DateTime.Now;

            Hesapla();
        }

        public string BilgiGetir()
        {
            return $"{IslemTarihi:dd.MM.yyyy HH:mm} | {Arac.Plaka} | {Unite.UniteNo} | {TuketilenEnerji:F1} kWh | {ToplamUcret:F2} TL";
        }

        public void Hesapla()
        {
            // Çok biçimlilik: AC veya DC ünitenin kendi EnerjiHesapla metodu çalışır
            double teorikEnerji = Unite.EnerjiHesapla(SarjSuresi);

            // Tüketilen enerji batarya kapasitesini aşamaz
            _tuketilenEnerji = Math.Min(teorikEnerji, Arac.BataryaKapasitesi);

            // Toplam ücret = enerji * birim fiyat
            _toplamUcret = _tuketilenEnerji * BirimFiyat;
        }
    }
}