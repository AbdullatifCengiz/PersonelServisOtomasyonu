using System.Linq;

namespace PersonelServisOtomasyonu
{
    public class AkilliAtama
    {
        private readonly IDepo<Arac> _araclar;

        public AkilliAtama(IDepo<Arac> araclar)
        {
            _araclar = araclar;
        }

        public Arac EnUygunAraciBul(string mahalle) =>
            _araclar.Listele()
                .Where(arac => arac.GuzergahBolgesi == mahalle && arac.BosKoltuk > 0)
                .OrderByDescending(arac => arac.BosKoltuk)
                .FirstOrDefault();
    }
}
