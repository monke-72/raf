namespace Raf.Models;

public class Takip
{
    public string TakipEdenId { get; set; } = string.Empty;
    public Kullanici TakipEden { get; set; } = null!;

    public string TakipEdilenId { get; set; } = string.Empty;
    public Kullanici TakipEdilen { get; set; } = null!;

    public DateTime Tarih { get; set; } = DateTime.UtcNow;
}
