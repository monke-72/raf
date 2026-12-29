namespace Raf.Models;

public enum RaporDurumu
{
    Bekliyor,
    Cozuldu
}

public class Rapor
{
    public int Id { get; set; }

    public int IncelemeId { get; set; }
    public Inceleme Inceleme { get; set; } = null!;

    public string RaporlayanId { get; set; } = string.Empty;
    public Kullanici Raporlayan { get; set; } = null!;

    public string Sebep { get; set; } = string.Empty;
    public RaporDurumu Durum { get; set; } = RaporDurumu.Bekliyor;
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
}
