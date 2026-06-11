using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MezunTakip.Data;
using MezunTakip.Models;

namespace MezunTakip.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? bolum, string? sirket)
    {
        var ilanlar = _context.IsIlanlari.Include(i => i.Kategori).Include(i => i.Kullanici).AsQueryable();

        if (!string.IsNullOrEmpty(bolum))
        {
            var kullaniciIds = await _context.MezunProfiller
                .Where(m => m.Bolum.Contains(bolum))
                .Select(m => m.KullaniciId)
                .ToListAsync();
            ilanlar = ilanlar.Where(i => kullaniciIds.Contains(i.KullaniciId));
        }

        if (!string.IsNullOrEmpty(sirket))
            ilanlar = ilanlar.Where(i => i.Sirket.Contains(sirket));

        var sonuc = await ilanlar.OrderByDescending(i => i.YayinTarihi).ToListAsync();
        ViewBag.Bolum = bolum;
        ViewBag.Sirket = sirket;
        return View(sonuc);
    }
}
