using ABCRetailers.Models;
//using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ABCRetailers.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IAzureStorageService _storageService;
        private const string PartitionKey = "Customer";

        public CustomerController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // GET: Customer
        public async Task<IActionResult> Index()
        {
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            return View(customers.OrderBy(c => c.FirstName));
        }

        // GET: Customer/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>(PartitionKey, id);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // GET: Customer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            customer.RowKey = Guid.NewGuid().ToString();
            customer.PartitionKey = PartitionKey;

            await _storageService.AddEntityAsync(customer);
            return RedirectToAction(nameof(Index));
        }

        // GET: Customer/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>(PartitionKey, id);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // POST: Customer/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Customer customer)
        {
            if (id != customer.RowKey) return NotFound();
            if (!ModelState.IsValid) return View(customer);

            customer.PartitionKey = PartitionKey;
            await _storageService.UpdateEntityAsync(customer);

            return RedirectToAction(nameof(Index));
        }

        // GET: Customer/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>(PartitionKey, id);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // POST: Customer/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _storageService.DeleteEntityAsync<Customer>(PartitionKey, id);
            return RedirectToAction(nameof(Index));
        }
    }
}
