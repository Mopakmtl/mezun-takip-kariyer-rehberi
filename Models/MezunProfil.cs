namespace MezunTakip.Models;

public class MezunProfil
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public int MezuniyetYili { get; set; }
    public string Bolum { get; set; }
    public string? SuAnkiSirket { get; set; }
    public string? Unvan { get; set; }
    public string? LinkedInLink { get; set; }
    public Kullanici? Kullanici { get; set; }
}
