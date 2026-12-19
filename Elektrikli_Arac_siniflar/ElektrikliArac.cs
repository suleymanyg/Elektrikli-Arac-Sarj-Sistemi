using System;

namespace Elektrikli_Arac_siniflar
{
    /// <summary>
    /// Kalıtım: Arac sınıfından türer, batarya kapasitesini ekler.
    /// </summary>
    public class ElektrikliArac : Arac
    {
        private double _bataryaKapasitesi;

        public double BataryaKapasitesi
        {
            get { return _bataryaKapasitesi; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Batarya kapasitesi 0'dan büyük olmalıdır.");
                _bataryaKapasitesi = value;
            }
        }

        // base(...) ile taban sınıfın kurucusu çağrılır
        public ElektrikliArac(string plaka, string markaModel, double bataryaKapasitesi)
            : base(plaka, markaModel)
        {
            BataryaKapasitesi = bataryaKapasitesi;
        }

        public override string BilgiGetir()
        {
            return $"{base.BilgiGetir()} ({BataryaKapasitesi} kWh)";
        }
    }
}