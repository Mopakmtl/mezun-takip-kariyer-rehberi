namespace MezunTakip.Models;

public class IsIlani
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public string Sirket { get; set; }
    public string Aciklama { get; set; }
    public DateTime YayinTarihi { get; set; }
    public int KategoriId { get; set; }
    public int KullaniciId { get; set; }
    public IlanKategori? Kategori { get; set; }
    public Kullanici? Kullanici { get; set; }
}
