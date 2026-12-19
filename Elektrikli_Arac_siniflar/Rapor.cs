using System;
using System.Collections.Generic;
using System.Linq;

namespace Elektrikli_Arac_siniflar
{
    public static class Rapor
    {
        public static double ToplamGelir(IEnumerable<IUcretlendirilebilir> islemler)
        {
            return islemler.Sum(i => i.ToplamUcret);
        }

        public static double ToplamEnerji(IEnumerable<IUcretlendirilebilir> islemler)
        {
            return islemler.Sum(i => i.TuketilenEnerji);
        }

        public static string Listele(IEnumerable<IBilgilendirilebilir> kayitlar)
        {
            return string.Join(Environment.NewLine, kayitlar.Select(k => k.BilgiGetir()));
        }
    }
}