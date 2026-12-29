using System.ComponentModel.DataAnnotations;

namespace Raf.Models;

public class ListeFormModel
{
    [Required(ErrorMessage = "Liste adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Liste adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Liste adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Herkes görebilsin")]
    public bool HerkeseAcik { get; set; } = true;
}

public class ListeDetayModel
{
    public Liste Liste { get; set; } = null!;
    public List<ListeOgesi> Ogeler { get; set; } = new();
    public bool SahibiMi { get; set; }
}
