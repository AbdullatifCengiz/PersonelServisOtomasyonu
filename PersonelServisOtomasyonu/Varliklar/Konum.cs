using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PersonelServisOtomasyonu
{
    public readonly struct Konum
    {
        private const double DunyaYaricapiKm = 6371;

        private static readonly string[] Desenler =
        {
            @"!3d(-?\d+\.\d+)!4d(-?\d+\.\d+)",
            @"@(-?\d+\.\d+),(-?\d+\.\d+)",
            @"search/(-?\d+\.\d+),\+?(-?\d+\.\d+)",
            @"^\s*(-?\d+\.\d+)\s*,\s*(-?\d+\.\d+)\s*$"
        };

        public double Enlem { get; }
        public double Boylam { get; }

        public Konum(double enlem, double boylam)
        {
            Enlem = enlem;
            Boylam = boylam;
        }

        public static bool Coz(string metin, out Konum konum)
        {
            foreach (string desen in Desenler)
            {
                Match eslesme = Regex.Match(metin ?? "", desen);
                if (!eslesme.Success) continue;

                double enlem = double.Parse(eslesme.Groups[1].Value, CultureInfo.InvariantCulture);
                double boylam = double.Parse(eslesme.Groups[2].Value, CultureInfo.InvariantCulture);
                if (Math.Abs(enlem) > 90 || Math.Abs(boylam) > 180) continue;

                konum = new Konum(enlem, boylam);
                return true;
            }
            konum = default;
            return false;
        }

        public double UzaklikKm(Konum diger)
        {
            double enlemFarki = Radyan(diger.Enlem - Enlem);
            double boylamFarki = Radyan(diger.Boylam - Boylam);
            double a = Math.Pow(Math.Sin(enlemFarki / 2), 2)
                     + Math.Cos(Radyan(Enlem)) * Math.Cos(Radyan(diger.Enlem)) * Math.Pow(Math.Sin(boylamFarki / 2), 2);
            return 2 * DunyaYaricapiKm * Math.Asin(Math.Sqrt(a));
        }

        public override string ToString() => FormattableString.Invariant($"{Enlem:0.######},{Boylam:0.######}");

        private static double Radyan(double derece) => derece * Math.PI / 180;
    }
}
