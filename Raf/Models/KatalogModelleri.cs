namespace Raf.Models;

public enum Siralama
{
    Ad,
    Yeni,
    Puan
}

public class KatalogFiltresi
{
    public string? Ara { get; set; }
    public MedyaTuru? Tur { get; set; }
    public int? TurId { get; set; }
    public int? YilMin { get; set; }
    public int? YilMax { get; set; }
    public int? MinPuan { get; set; }
    public Siralama Sirala { get; set; } = Siralama.Ad;
    public int Sayfa { get; set; } = 1;

    public bool DetayliMi => TurId.HasValue || YilMin.HasValue || YilMax.HasValue
                             || MinPuan.HasValue || Sirala != Siralama.Ad;
}

public class KatalogSatiri
{
    public Icerik Icerik { get; set; } = null!;
    public double? OrtalamaPuan { get; set; }
}

public class KatalogModel
{
    public KatalogFiltresi Filtre { get; set; } = new();
    public List<KatalogSatiri> Satirlar { get; set; } = new();
    public List<Tur> Turler { get; set; } = new();
    public int ToplamSayi { get; set; }
    public int ToplamSayfa { get; set; }
}
