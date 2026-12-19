namespace Elektrikli_Arac_siniflar
{
    /// <summary>Alternatif akım (AC) şarj ünitesi.</summary>
    public class ACSarjUnitesi : SarjUnitesi
    {
        public override string UniteTuru => "AC";
        protected override double GucUstSiniri => 22;

        public ACSarjUnitesi(string uniteNo, double maksimumGuc)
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