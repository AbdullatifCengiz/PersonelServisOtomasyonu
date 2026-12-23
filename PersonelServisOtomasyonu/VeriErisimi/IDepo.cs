using System.Collections.Generic;

namespace PersonelServisOtomasyonu
{
    public interface IDepo<T> where T : IVarlik
    {
        List<T> Listele();
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}
