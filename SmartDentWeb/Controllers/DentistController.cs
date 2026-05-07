using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Collections.Generic;
using SmartDentWeb.Data;
using SmartDentWeb.Entity;

namespace SmartDentWeb.Controllers
{
    public class DentistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DentistController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(); // Views/Dentist/Index.cshtml
        }

        [HttpPost]
        public async Task<IActionResult> UploadXray(string patientName, string disease, IFormFile xrayFile)
        {
            if (xrayFile == null || xrayFile.Length == 0)
            {
                ViewData["Error"] = "Lütfen bir röntgen dosyası yükleyin.";
                return View("Index");
            }

            // Hasta adıyla eşleştirme
            if (string.IsNullOrEmpty(patientName))
            {
                ViewData["Error"] = "Hasta adı zorunludur.";
                return View("Index");
            }

            var patient = _context.Patients.FirstOrDefault(p => p.FullName == patientName);
            if (patient == null)
            {
                ViewData["Error"] = "Bu isimde bir hasta bulunamadı.";
                return View("Index");
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = Path.GetFileName(xrayFile.FileName);
            var inputImagePath = Path.Combine(uploadsFolder, fileName);
            var processedImagePath = Path.Combine(uploadsFolder, "processed_" + fileName);
            var segmentedImagePath = Path.Combine(uploadsFolder, "segmented_" + fileName);

            using (var stream = new FileStream(inputImagePath, FileMode.Create))
            {
                await xrayFile.CopyToAsync(stream);
            }

            // 1. Hastalık tahmini için predict_dental.py scriptini çalıştır
            string predictResult = RunPythonScript("predict_dental.py", inputImagePath, processedImagePath);
            List<Dictionary<string, object>> predictions = null;

            try
            {
                var resultJson = JsonSerializer.Deserialize<Dictionary<string, object>>(predictResult ?? "{}");
                if (resultJson != null && resultJson.TryGetValue("status", out var status) && status?.ToString() == "success")
                {
                    if (resultJson.TryGetValue("predictions", out var predictionsJson) && predictionsJson != null)
                    {
                        predictions = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(predictionsJson.ToString() ?? "[]");
                    }
                }
                else
                {
                    ViewData["Error"] = resultJson != null && resultJson.TryGetValue("message", out var message)
                        ? $"Model hatası: {message}"
                        : "Bilinmeyen bir hata oluştu.";
                    return View("Index");
                }
            }
            catch (Exception ex)
            {
                ViewData["Error"] = $"Sonuç işlenirken hata: {ex.Message}";
                return View("Index");
            }

            // 2. Segmentasyon için segment_dental.py scriptini çalıştır
            string segmentResult = RunPythonScript("segment_dental.py", inputImagePath, segmentedImagePath);
            string segmentedImageResult = !string.IsNullOrEmpty(segmentResult) ? segmentResult.Trim() : null;

            // Tespit edilen hastalıkları JSON formatında sakla
            string detectedDiseases = predictions != null && predictions.Any()
                ? JsonSerializer.Serialize(predictions.Select(p => new { label = p["label"], score = p["score"] }))
                : "[]";

            // Veritabanına kaydet
            var xRayImage = new XRayImage
            {
                PatientID = patient.PatientID,
                OriginalImagePath = $"/uploads/{fileName}",
                ProcessedImagePath = $"/uploads/processed_{fileName}",
                SegmentedImagePath = segmentedImageResult != null ? $"/uploads/segmented_{fileName}" : null,
                DetectedDiseases = detectedDiseases,
                UploadDate = DateTime.Now
            };

            _context.XRayImages.Add(xRayImage);
            await _context.SaveChangesAsync();

            // ViewData ile sonuçları gönder
            ViewData["PatientName"] = patientName;
            ViewData["DiseaseInput"] = string.IsNullOrEmpty(disease) ? "Belirtilmedi" : disease;
            ViewData["XrayPath"] = $"/uploads/{fileName}";
            ViewData["ProcessedImagePath"] = $"/uploads/processed_{fileName}";
            ViewData["Predictions"] = predictions;
            ViewData["SegmentedImagePath"] = segmentedImageResult != null ? $"/uploads/segmented_{fileName}" : null;

            return View("Index");
        }

        private string RunPythonScript(string scriptName, string inputImagePath, string outputImagePath)
        {
            try
            {
                string pythonExe = "python";
                string pythonScript = Path.Combine(Directory.GetCurrentDirectory(), "Scripts", scriptName);
                string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "Models", scriptName == "predict_dental.py" ? "model_epoch_19.pth" : "unet_model_improved.pth");

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"\"{pythonScript}\" \"{modelPath}\" \"{inputImagePath}\" \"{outputImagePath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(startInfo) ?? throw new InvalidOperationException("Process başlatılamadı"))
                {
                    string result = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(error))
                    {
                        ViewData["Error"] = $"Python hatası ({scriptName}): {error}";
                        return JsonSerializer.Serialize(new { status = "error", message = error });
                    }

                    return result?.Trim() ?? JsonSerializer.Serialize(new { status = "error", message = "Python scriptinden sonuç alınamadı." });
                }
            }
            catch (Exception ex)
            {
                ViewData["Error"] = $"Script çalıştırılırken hata ({scriptName}): {ex.Message}";
                return JsonSerializer.Serialize(new { status = "error", message = ex.Message });
            }
        }
    }
}