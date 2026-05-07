using Microsoft.AspNetCore.Mvc;
using SmartDentWeb.Data;
using SmartDentWeb.Entity;

namespace SmartDentWeb.Controllers
{
    public class HastaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HastaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult TcLogin(string tcNo)
        {
            if (string.IsNullOrEmpty(tcNo) || tcNo.Length != 11 || !tcNo.All(char.IsDigit))
            {
                ViewData["Error"] = "Geçerli bir 11 haneli TC Kimlik No giriniz.";
                return View("HastaGiris"); // Hata varsa giriş sayfasına geri dön
            }

            // Veritabanından hasta bilgilerini çek
            var patient = _context.Patients.FirstOrDefault(p => p.TCNo == tcNo);
            if (patient == null)
            {
                ViewData["Error"] = "Bu TC Kimlik No ile kayıtlı bir hasta bulunamadı.";
                return View("HastaGiris");
            }

            // Hasta bilgilerini ViewBag ile Patient sayfasına taşı
            ViewBag.FullName = patient.FullName;
            ViewBag.BirthDate = patient.BirthDate.ToString("yyyy-MM-dd");
            ViewBag.Phone = patient.Phone;
            ViewBag.Email = patient.Email;

            return View("Patient"); // Patient.cshtml sayfasına yönlendir
        }

        public IActionResult HastaGiris()
        {
            return View(); // Views/Hasta/HastaGiris.cshtml
        }
    }
}