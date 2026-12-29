using System.ComponentModel.DataAnnotations;

namespace Raf.Models;

public class PanelModel
{
    public int IcerikSayisi { get; set; }
    public int TurSayisi { get; set; }
    public int KullaniciSayisi { get; set; }
    public int BekleyenRaporSayisi { get; set; }
}

public class IcerikFormModel
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = string.Empty;

    [Display(Name = "Medya türü")]
    public MedyaTuru MedyaTuru { get; set; }

    [Range(1870, 2100, ErrorMessage = "Çıkış yılı 1870 ile 2100 arasında olmalıdır.")]
    [Display(Name = "Çıkış yılı")]
    public int? CikisYili { get; set; }

    [StringLength(4000, ErrorMessage = "Açıklama en fazla 4000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin.")]
    [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
    [Display(Name = "Görsel adresi")]
    public string? GorselUrl { get; set; }

    [Display(Name = "Türler")]
    public List<int> TurIdler { get; set; } = new();
}

public class TurFormModel
{
    [Required(ErrorMessage = "Tür adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Tür adı")]
    public string Ad { get; set; } = string.Empty;
}

public class KullaniciSatiri
{
    public string Id { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime KayitTarihi { get; set; }
    public string? Rol { get; set; }
}
