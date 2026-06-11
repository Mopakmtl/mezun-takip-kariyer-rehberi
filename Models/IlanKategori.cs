namespace MezunTakip.Models;

public class IlanKategori
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public ICollection<IsIlani>? IsIlanlari { get; set; }
}
