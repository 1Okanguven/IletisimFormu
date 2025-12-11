using Microsoft.AspNetCore.Mvc;
using IletisimFormu.Models;
using IletisimFormu;
using Microsoft.EntityFrameworkCore; // Bunu ekledik, hata vermesin diye

namespace IletisimFormu.Controllers
{
    public class IletisimController : Controller
    {
        private readonly AppDbContext _context;

        public IletisimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(model);
                _context.SaveChanges();
                ViewBag.Mesaj = "Mesajınız başarıyla gönderildi!";
                ModelState.Clear();
                return View();
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Listele()
        {
            // İŞTE ÇÖZÜM BURADA:
            // Veritabanından listeyi çekip View parantezinin içine koyuyoruz.
            var mesajlar = _context.ContactMessages.OrderByDescending(x => x.CreatedAt).ToList();

            return View(mesajlar);
        }
    }
}