using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuuMarket.Data;
using PuuMarket.Models;
using PuuMarket.ViewModel;

namespace PuuMarket.Controllers
{
    // Toodete kontroller
    public class ProductController : Controller
    {
        // Andmebaasi kontekst
        private readonly PuuMarketContext _context;

        // Konstruktor
        public ProductController(PuuMarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string category)
        {
            var products = _context.Products
                .Select(p => new ProductIndexViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Category = p.Category,
                    CreatedAt = p.CreatedAt
                });

            // Otsingut kategooria järgi
            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category == category);
            }

            // Otsingut nime järgi
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString));
            }

            // Sorteerimine kuupäeva järgi
            var result = await products.OrderByDescending(p => p.CreatedAt).ToListAsync();

            return View(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
    
            if (id == null)
            {
                return NotFound();
            }


            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            // Teisendab ProductDetailsViewModel'iks
            var vm = new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                Category = product.Category,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };

            if (product == null)
            {
                return NotFound();
            }

            return View(vm);
        }

        // GET: Product/Create - Kuvab vormi toote lisamiseks
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product/Create - Salvestab uue toote andmebaasi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel vm)
        {
            // Kontrollib, kas model on valiidne
            if (ModelState.IsValid)
            {
                // Loob uue toote
                var product = new Product
                {
                    Name = vm.Name,
                    Price = vm.Price,
                    Quantity = vm.Quantity,
                    Category = vm.Category,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                // Lisab toote andmebaasi
                _context.Add(product);
                // Salvestab muudatused
                await _context.SaveChangesAsync();
                // Suunab Index lehele
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        // GET: Product/Update/5 - Kuvab vormi toote redigeerimiseks
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            // Kontrollib, kas id on olemas
            if (id == null)
            {
                return NotFound();
            }

            // Leiab toote id järgi
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            // Kontrollib, kas toode on leitud
            if (product == null)
            {
                return NotFound();
            }

            // Teisendab ProductUpdateViewModel'iks
            var vm = new ProductUpdateViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                Category = product.Category
            };

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductUpdateViewModel vm)
        {

            if (ModelState.IsValid)
            {
  
                var product = new Product
                {
                    Id = vm.Id,
                    Name = vm.Name,
                    Price = vm.Price,
                    Quantity = vm.Quantity,
                    Category = vm.Category,
                    UpdatedAt = DateTime.Now
                };

                // Uuendab toote andmebaasis
                _context.Update(product);
                // Salvestab muudatused
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            // Kontrollib, kas id on olemas
            if (id == null)
            {
                return NotFound();
            }

            // Leiab toote id järgi
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            // Kontrollib, kas toode on leitud
            if (product == null)
            {
                return NotFound();
            }

  
            var vm = new ProductDeleteViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                Category = product.Category
            };

            return View(vm);
        }

   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Loob toote objekti ainult id'ga
            var product = new Product { Id = id };

            // Eemaldab toote andmebaasist
            _context.Products.Remove(product);
            // Salvestab muudatused
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}