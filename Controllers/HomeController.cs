using Microsoft.AspNetCore.Mvc;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels; // <-- correct namespace for HomeViewModel
using ABCRetailers.Services;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;


namespace ABCRetailers.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public HomeController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            var products = await _storageService.GetAllEntitiesAsync<Product>();
            var orders = await _storageService.GetAllEntitiesAsync<Order>();

            var viewModel = new HomeViewModel
            {
                FeaturedProducts = products.Take(5).ToList(),
                CustomerCount = customers.Count,
                ProductCount = products.Count,
                OrderCount = orders.Count
            };

            return View(viewModel);
        }

        // GET: Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // POST: Home/InitializeStorage
        [HttpPost]
        public async Task<IActionResult> InitializeStorage()
        {
            try
            {
                // Trigger Azure Table initialization
                await _storageService.GetAllEntitiesAsync<Customer>();
                TempData["Success"] = "Azure Storage initialized successfully!";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = $"Failed to initialize storage: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // Error Page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
