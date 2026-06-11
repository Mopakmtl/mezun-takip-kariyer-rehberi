using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MezunTakip.Data;
using MezunTakip.Models;

namespace MezunTakip.Controllers;

public class MezunProfilController : Controller
{
    private readonly AppDbContext _context;

    public MezunProfilController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Create()
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        if (await _context.MezunProfiller.AnyAsync(m => m.KullaniciId == kullaniciId.Value))
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(MezunProfil profil)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        profil.KullaniciId = kullaniciId.Value;
        _context.MezunProfiller.Add(profil);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Edit()
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var profil = await _context.MezunProfiller.FirstOrDefaultAsync(m => m.KullaniciId == kullaniciId.Value);
        if (profil == null) return RedirectToAction("Create");
        return View(profil);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(MezunProfil profil)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var existing = await _context.MezunProfiller.FirstOrDefaultAsync(m => m.KullaniciId == kullaniciId.Value);
        if (existing == null) return RedirectToAction("Create");
        existing.MezuniyetYili = profil.MezuniyetYili;
        existing.Bolum = profil.Bolum;
        existing.SuAnkiSirket = profil.SuAnkiSirket;
        existing.Unvan = profil.Unvan;
        existing.LinkedInLink = profil.LinkedInLink;
        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Home");
    }
}
