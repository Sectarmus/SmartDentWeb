using Microsoft.AspNetCore.Mvc;
using SmartDentWeb.Data;
using SmartDentWeb.Entity;
using System.Text.Json;

namespace SmartDentWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(); // Views/Home/Index.cshtml
        }

        public IActionResult Dentist()
        {
            return RedirectToAction("Index", "Dentist"); // DentistController'ın Index action'ına yönlendir
        }

        public IActionResult Patient()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View(); // Views/Home/Register.cshtml
        }

        [HttpPost]
        public IActionResult RegisterSubmit(string fullName, string tCNo, string birthDate, string phone, string email)
        {
            // Form verilerini kontrol et
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(tCNo) || string.IsNullOrEmpty(birthDate) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
            {
                ViewData["Error"] = "Tüm alanlar doldurulmalıdır.";
                return View("Register"); // Hata varsa Register.cshtml geri dön
            }

            // TC Kimlik No 11 haneli olmalı
            if (tCNo.Length != 11 || !tCNo.All(char.IsDigit))
            {
                ViewData["Error"] = "TC Kimlik No 11 haneli olmalı ve sadece rakamlardan oluşmalı.";
                return View("Register");
            }

            if (!DateTime.TryParse(birthDate, out DateTime parsedBirthDate))
            {
                ViewData["Error"] = "Doğum tarihi geçersiz formatta.";
                return View("Register");
            }

            var patient = new Patient
            {
                FullName = fullName,
                TCNo = tCNo,
                BirthDate = DateOnly.FromDateTime(parsedBirthDate),
                Phone = phone,
                Email = email
            };

            // Veritabanına ekle
            try
            {
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ViewData["Error"] = $"Veritabanına kayıt sırasında hata oluştu: {ex.Message}";
                return View("Register");
            }

            // Verileri ViewBag ile RegisterSuccess sayfasına taşı
            ViewBag.FullName = fullName;
            ViewBag.BirthDate = birthDate;
            ViewBag.Phone = phone;
            ViewBag.Email = email;

            // Başarılıysa RegisterSuccess.cshtml sayfasına yönlendir
            return View("RegisterSuccess");
        }

        [HttpGet]
        public IActionResult TcLogin()
        {
            return View(); // TcLogin.cshtml sayfasını aç
        }

        [HttpPost]
        public IActionResult TcLogin(string tcNo)
        {
            if (string.IsNullOrEmpty(tcNo) || tcNo.Length != 11 || !tcNo.All(char.IsDigit))
            {
                ViewData["Error"] = "Geçerli bir 11 haneli TC Kimlik No giriniz.";
                return View("TcLogin");
            }

            var patient = _context.Patients.FirstOrDefault(p => p.TCNo == tcNo);
            if (patient == null)
            {
                ViewData["Error"] = "Bu TC Kimlik No ile kayıtlı bir hasta bulunamadı.";
                return View("TcLogin");
            }

            // Hasta bilgilerini ViewBag ile taşı
            ViewBag.FullName = patient.FullName;
            ViewBag.BirthDate = patient.BirthDate.ToString("dd.MM.yyyy");
            ViewBag.Phone = patient.Phone;
            ViewBag.Email = patient.Email;
            ViewBag.PatientID = patient.PatientID;

            // Hastaya ait röntgen görüntülerini çek
            var xRayImages = _context.XRayImages
                .Where(x => x.PatientID == patient.PatientID)
                .OrderByDescending(x => x.UploadDate)
                .ToList();
            ViewBag.XRayImages = xRayImages;

            // Hastalık geçmişini oluştur
            var diseaseHistory = new List<(string Disease, string Date)>();
            foreach (var xRay in xRayImages)
            {
                if (!string.IsNullOrEmpty(xRay.DetectedDiseases) && xRay.DetectedDiseases != "[]")
                {
                    var diseases = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(xRay.DetectedDiseases);
                    foreach (var disease in diseases)
                    {
                        string diseaseLabel = disease["label"].ToString();
                        string date = xRay.UploadDate.ToString("dd.MM.yyyy");
                        diseaseHistory.Add((diseaseLabel, date));
                    }
                }
            }
            ViewBag.DiseaseHistory = diseaseHistory;

            return View("Patient");
        }
    }
}