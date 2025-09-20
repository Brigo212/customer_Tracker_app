using CustomerTrackerApp.Models;
using CustomerTrackerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTrackerApp.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService _service;
        private const int PageSize = 10;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        // GET: /Customers/Index
        [HttpGet]
        public async Task<IActionResult> Index(string? sortOrder, string? nameFilter, string? vatFilter, int page = 1)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["VatSort"] = sortOrder == "vat" ? "vat_desc" : "vat";
            ViewData["CurrentNameFilter"] = nameFilter;
            ViewData["CurrentVatFilter"] = vatFilter;

            var model = await _service.GetPagedAsync(nameFilter, vatFilter, sortOrder, page, PageSize);
            return View(model);
        }

        // GET: /Customers/Manage
        [HttpGet]
        public async Task<IActionResult> Manage(int? id)
        {
            if (id == null)
            {
                
                return View(new Customer());
            }

            var entity = await _service.GetAsync(id.Value);
            if (entity == null)
            {
                return NotFound();
            }

            
            return View(entity);
        }

        // POST: /Customers/Manage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manage(Customer input)
        {
            if (!ModelState.IsValid)
            {
                // Show validation errors on same page
                return View(input);
            }

            bool isNew = (input.Id == 0);
            var ok = await _service.AddOrUpdateAsync(input);

            if (!ok)
            {
                TempData["Error"] = "Something went wrong. Please try again.";
                return View(input);
            }

            if (isNew)
            {
                
                TempData["Success"] = "Customer added successfully!";
                return RedirectToAction(nameof(Manage));
            }
            else
            {
               
                TempData["Success"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Manage), new { id = input.Id });
            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
