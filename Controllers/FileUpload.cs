using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ABCRetailers.Controllers
{
    public class FileUploadController : Controller
    {
        private readonly IAzureStorageService _storageService;
        private const string Container = "payment-proofs";

        public FileUploadController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // Keep Index to work with layout links
        public IActionResult Index()
        {
            return View(new FileUpload());
        }

        // ... other code ...

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FileUpload model)
        {
            if (!ModelState.IsValid) return View(model);

            // CORRECTED: Changed 'ProoofOfPayment' to 'ProofOfPayment'
            if (model.ProofOfPayment != null) // FIXED HERE
            {
                try
                {
                    // CORRECTED: Also fixed the typo in this line
                    string fileUrl = await _storageService.UploadFileAsync(model.ProofOfPayment, Container); // FIXED HERE
                    TempData["Success"] = "File uploaded successfully!";
                    TempData["FileUrl"] = fileUrl;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error uploading file: {ex.Message}");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Please select a file to upload.");
            return View(model);
        }

     
    }
}