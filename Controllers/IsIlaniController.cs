using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MezunTakip.Data;
using MezunTakip.Models;

namespace MezunTakip.Controllers;

public class IsIlaniController : Controller
{
    private readonly AppDbContext _context;

    public IsIlaniController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? sirket, int? kategoriId)
    {
        var ilanlar = _context.IsIlanlari.Include(i => i.Kategori).Include(i => i.Kullanici).AsQueryable();
        if (!string.IsNullOrEmpty(sirket))
            ilanlar = ilanlar.Where(i => i.Sirket.Contains(sirket));
        if (kategoriId.HasValue)
            ilanlar = ilanlar.Where(i => i.KategoriId == kategoriId.Value);
        ViewBag.Kategoriler = await _context.IlanKategoriler.ToListAsync();
        ViewBag.Sirket = sirket;
        ViewBag.KategoriId = kategoriId;
        return View(await ilanlar.OrderByDescending(i => i.YayinTarihi).ToListAsync());
    }

    public IActionResult Create()
    {
        if (HttpContext.Session.GetInt32("KullaniciId") == null)
            return RedirectToAction("Login", "Kullanici");
        ViewBag.Kategoriler = _context.IlanKategoriler.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(IsIlani ilan)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        ilan.KullaniciId = kullaniciId.Value;
        ilan.YayinTarihi = DateTime.Now;
        _context.IsIlanlari.Add(ilan);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var ilan = await _context.IsIlanlari.FirstOrDefaultAsync(i => i.Id == id && i.KullaniciId == kullaniciId.Value);
        if (ilan == null) return RedirectToAction("Index");
        ViewBag.Kategoriler = await _context.IlanKategoriler.ToListAsync();
        return View(ilan);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(IsIlani ilan)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var existing = await _context.IsIlanlari.FirstOrDefaultAsync(i => i.Id == ilan.Id && i.KullaniciId == kullaniciId.Value);
        if (existing == null) return RedirectToAction("Index");
        existing.Baslik = ilan.Baslik;
        existing.Sirket = ilan.Sirket;
        existing.Aciklama = ilan.Aciklama;
        existing.KategoriId = ilan.KategoriId;
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var ilan = await _context.IsIlanlari.FirstOrDefaultAsync(i => i.Id == id && i.KullaniciId == kullaniciId.Value);
        if (ilan == null) return RedirectToAction("Index");
        _context.IsIlanlari.Remove(ilan);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
