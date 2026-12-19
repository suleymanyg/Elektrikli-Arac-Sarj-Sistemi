namespace Elektrikli_Arac_siniflar
{
    /// <summary>Doğru akım (DC) hızlı şarj ünitesi.</summary>
    public class DCSarjUnitesi : SarjUnitesi
    {
        public override string UniteTuru => "DC";
        protected override double GucUstSiniri => 350;

        public DCSarjUnitesi(string uniteNo, double maksimumGuc)
            : base(uniteNo, maksimumGuc)
        {
        }

        // Soyut metodun uygulanışı (override)
        public override double EnerjiHesapla(int sureDk)
        {
            // Enerji (kWh) = Güç (kW) * Süre (dk) / 60
            return (MaksimumGuc * sureDk) / 60.0;
        }
    }
}