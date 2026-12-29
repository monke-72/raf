using Microsoft.AspNetCore.Identity;

namespace Raf.Models;

public class Kullanici : IdentityUser
{
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;

    public ICollection<Inceleme> Incelemeler { get; set; } = new List<Inceleme>();

    public ICollection<Liste> Listeler { get; set; } = new List<Liste>();

    public ICollection<Takip> TakipEttikleri { get; set; } = new List<Takip>();

    public ICollection<Takip> Takipcileri { get; set; } = new List<Takip>();
}
