using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MezunTakip.Data;
using MezunTakip.Models;

namespace MezunTakip.Controllers;

public class KullaniciController : Controller
{
    private readonly AppDbContext _context;

    public KullaniciController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(Kullanici kullanici)
    {
        if (await _context.Kullanicilar.AnyAsync(k => k.Email == kullanici.Email))
        {
            ModelState.AddModelError("Email", "Bu email zaten kayıtlı.");
            return View(kullanici);
        }
        kullanici.KayitTarihi = DateTime.Now;
        _context.Kullanicilar.Add(kullanici);
        await _context.SaveChangesAsync();
        HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string sifre)
    {
        var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Email == email && k.Sifre == sifre);
        if (kullanici == null)
        {
            ModelState.AddModelError("", "Email veya şifre hatalı.");
            return View();
        }
        HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Profile()
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login");
        var kullanici = await _context.Kullanicilar.FindAsync(kullaniciId.Value);
        if (kullanici == null) return RedirectToAction("Login");
        return View(kullanici);
    }
}
