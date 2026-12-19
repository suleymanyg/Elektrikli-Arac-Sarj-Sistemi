using System;

namespace Elektrikli_Arac_siniflar
{
    /// <summary>
    /// Soyut taban sınıf: AC ve DC şarj ünitelerinin ortak yapısı.
    /// </summary>
    public abstract class SarjUnitesi : IBilgilendirilebilir
    {
        private string _uniteNo;
        private double _maksimumGuc;

        public string UniteNo
        {
            get { return _uniteNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ünite no boş bırakılamaz.");
                _uniteNo = value.Trim().ToUpper();
            }
        }

        // Türetilmiş sınıflar bu değerleri kendileri belirler
        public abstract string UniteTuru { get; }
        protected abstract double GucUstSiniri { get; }

        public double MaksimumGuc
        {
            get { return _maksimumGuc; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Şarj gücü 0'dan büyük olmalıdır.");
                if (value > GucUstSiniri)
                    throw new ArgumentException($"{UniteTuru} ünite için maksimum güç {GucUstSiniri} kW'ı aşamaz.");
                _maksimumGuc = value;
            }
        }

        // Soyut metot: gövdesi yoktur, her alt sınıf kendi gövdesini yazmak zorundadır
        public abstract double EnerjiHesapla(int sureDk);

        protected SarjUnitesi(string uniteNo, double maksimumGuc)
        {
            UniteNo = uniteNo;
            MaksimumGuc = maksimumGuc;
        }

        public virtual string BilgiGetir()
        {
            return $"{UniteNo} ({UniteTuru} - {MaksimumGuc} kW)";
        }

        public override string ToString()
        {
            return BilgiGetir();
        }
    }
}