using DevExpress.XtraEditors.Controls;

namespace PersonelServisOtomasyonu
{
    public class TurkceYerellestirici : Localizer
    {
        public override string Language => "Türkçe";

        public override string GetLocalizedString(StringId id)
        {
            switch (id)
            {
                case StringId.XtraMessageBoxYesButtonText: return "&Evet";
                case StringId.XtraMessageBoxNoButtonText: return "&Hayır";
                case StringId.XtraMessageBoxOkButtonText: return "&Tamam";
                default: return base.GetLocalizedString(id);
            }
        }
    }
}
