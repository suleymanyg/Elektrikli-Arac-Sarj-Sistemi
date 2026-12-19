using System;

namespace Elektrikli_Arac_siniflar
{
    /// <summary>
    /// Taban (base) sınıf: her aracın ortak özellikleri.
    /// </summary>
    public class Arac : IBilgilendirilebilir
    {
        // Kapsülleme: alanlar private
        private string _plaka;
        private string _markaModel;

        public string Plaka
        {
            get { return _plaka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plaka boş bırakılamaz.");
                _plaka = value.Trim().ToUpper();
            }
        }

        public string MarkaModel
        {
            get { return _markaModel; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka / Model boş bırakılamaz.");
                _markaModel = value.Trim();
            }
        }

        // Kurucu metot
        public Arac(string plaka, string markaModel)
        {
            Plaka = plaka;
            MarkaModel = markaModel;
        }

        // Türetilmiş sınıflar override edebilir
        public virtual string BilgiGetir()
        {
            return $"{Plaka} - {MarkaModel}";
        }

        public override string ToString()
        {
            return BilgiGetir();
        }
    }
}