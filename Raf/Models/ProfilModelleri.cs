namespace Raf.Models;

public class ProfilModel
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public DateTime KayitTarihi { get; set; }
    public int TakipciSayisi { get; set; }
    public int TakipEdilenSayisi { get; set; }
    public bool KendiProfiliMi { get; set; }
    public bool TakipEdiyorMu { get; set; }
    public List<Inceleme> Incelemeler { get; set; } = new();
    public List<Liste> Listeler { get; set; } = new();
}

public class TakipListesiModel
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Baslik { get; set; } = string.Empty;
    public List<string> KullaniciAdlari { get; set; } = new();
}

public class AkisModel
{
    public List<Inceleme> Incelemeler { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
}
