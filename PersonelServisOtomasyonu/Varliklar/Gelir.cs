namespace PersonelServisOtomasyonu
{
    public class Gelir : FinansHareketi
    {
        public override decimal KasaEtkisi => Tutar;
    }
}
