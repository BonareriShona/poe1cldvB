using ABCRetailers.Models;
//using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ABCRetailers.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IAzureStorageService _storageService;
        private const string PartitionKey = "Order";

        public OrdersController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _storageService.GetAllEntitiesAsync<Order>();
            return View(orders);
        }

        // GET: Orders/Details/{rowKey}
        public async Task<IActionResult> Details(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return NotFound();

            var order = await _storageService.GetEntityAsync<Order>(PartitionKey, rowKey);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            var order = new Order
            {
                OrderDate = DateTime.Today,
                Status = "Submitted"
            };
            return View(order);
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            if (!ModelState.IsValid) return View(order);

            order.PartitionKey = PartitionKey;
            order.RowKey = Guid.NewGuid().ToString();
            order.TotalPrice = order.Quantity * order.UnitPrice;

            await _storageService.AddEntityAsync(order);
            return RedirectToAction(nameof(Index));
        }

        // GET: Orders/Edit/{rowKey}
        public async Task<IActionResult> Edit(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return NotFound();

            var order = await _storageService.GetEntityAsync<Order>(PartitionKey, rowKey);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: Orders/Edit/{rowKey}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string rowKey, Order order)
        {
            if (string.IsNullOrEmpty(rowKey) || order == null) return NotFound();
            if (!ModelState.IsValid) return View(order);

            order.PartitionKey = PartitionKey;
            order.RowKey = rowKey;
            order.TotalPrice = order.Quantity * order.UnitPrice;

            await _storageService.UpdateEntityAsync(order);
            return RedirectToAction(nameof(Index));
        }

        // GET: Orders/Delete/{rowKey}
        public async Task<IActionResult> Delete(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return NotFound();

            var order = await _storageService.GetEntityAsync<Order>(PartitionKey, rowKey);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: Orders/Delete/{rowKey}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return NotFound();

            await _storageService.DeleteEntityAsync<Order>(PartitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
