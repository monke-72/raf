namespace Raf.Models;

public class ListeOgesi
{
    public int ListeId { get; set; }
    public Liste Liste { get; set; } = null!;

    public int IcerikId { get; set; }
    public Icerik Icerik { get; set; } = null!;

    public int Sira { get; set; }
    public string? Not { get; set; }
}
