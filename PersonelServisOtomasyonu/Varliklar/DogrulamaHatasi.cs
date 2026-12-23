using System;

namespace PersonelServisOtomasyonu
{
    public class DogrulamaHatasi : Exception
    {
        public DogrulamaHatasi(string mesaj) : base(mesaj) { }
    }
}
