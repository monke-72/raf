namespace Raf.Models;

public class Liste
{
    public int Id { get; set; }

    public string KullaniciId { get; set; } = string.Empty;
    public Kullanici Kullanici { get; set; } = null!;

    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool HerkeseAcik { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public ICollection<ListeOgesi> Ogeler { get; set; } = new List<ListeOgesi>();
}
