using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuuMarket.Data;
using PuuMarket.Models;
using PuuMarket.ViewModel;

namespace PuuMarket.Controllers
{
    // Töötajate kontroller
    public class WorkerController : Controller
    {
        // Andmebaasi kontekst
        private readonly PuuMarketContext _context;

        public WorkerController(PuuMarketContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(string searchString)
        {
            // Leiab kõik töötajad ja teisendab need WorkerIndexViewModel'iks
            var workers = _context.Workers
                .Select(w => new WorkerIndexViewModel
                {
                    Id = w.Id,
                    FirstMidName = w.FirstMidName,
                    LastName = w.LastName,
                    Position = w.Position,
                    Salary = w.Salary,
                    HireDate = w.HireDate,
                    PhoneNumber = w.PhoneNumber
                });


            if (!string.IsNullOrEmpty(searchString))
            {
                workers = workers.Where(w => w.LastName.Contains(searchString) || w.FirstMidName.Contains(searchString));
            }

            // Sorteerimine perekonnanime järgi
            var result = await workers.OrderBy(w => w.LastName).ToListAsync();

            return View(result);
        }


        public async Task<IActionResult> Details(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }

  
            var worker = await _context.Workers
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == id);

 
            var vm = new WorkerDetailsViewModel
            {
                Id = worker.Id,
                FirstMidName = worker.FirstMidName,
                LastName = worker.LastName,
                Position = worker.Position,
                Salary = worker.Salary,
                HireDate = worker.HireDate,
                PhoneNumber = worker.PhoneNumber,
                CreatedAt = worker.CreatedAt,
                UpdatedAt = worker.UpdatedAt
            };

            if (worker == null)
            {
                return NotFound();
            }

            return View(vm);
        }

      
        public IActionResult Create()
        {
            return View();
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkerCreateViewModel vm)
        {
     
            if (ModelState.IsValid)
            {
    
                var worker = new Worker
                {
                    FirstMidName = vm.FirstMidName,
                    LastName = vm.LastName,
                    Position = vm.Position,
                    Salary = vm.Salary,
                    HireDate = vm.HireDate,
                    PhoneNumber = vm.PhoneNumber,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Add(worker);
      
                await _context.SaveChangesAsync();
       
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
     
            if (id == null)
            {
                return NotFound();
            }

     
            var worker = await _context.Workers
                .FirstOrDefaultAsync(w => w.Id == id);

    
            if (worker == null)
            {
                return NotFound();
            }

      
            var vm = new WorkerUpdateViewModel
            {
                Id = worker.Id,
                FirstMidName = worker.FirstMidName,
                LastName = worker.LastName,
                Position = worker.Position,
                Salary = worker.Salary,
                HireDate = worker.HireDate,
                PhoneNumber = worker.PhoneNumber
            };

            return View(vm);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(WorkerUpdateViewModel vm)
        {
     
            if (ModelState.IsValid)
            {
       
                var worker = new Worker
                {
                    Id = vm.Id,
                    FirstMidName = vm.FirstMidName,
                    LastName = vm.LastName,
                    Position = vm.Position,
                    Salary = vm.Salary,
                    HireDate = vm.HireDate,
                    PhoneNumber = vm.PhoneNumber,
                    UpdatedAt = DateTime.Now
                };

  
                _context.Update(worker);
 
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
  
            if (id == null)
            {
                return NotFound();
            }


            var worker = await _context.Workers
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == id);

 
            if (worker == null)
            {
                return NotFound();
            }

  
            var vm = new WorkerDeleteViewModel
            {
                Id = worker.Id,
                FirstMidName = worker.FirstMidName,
                LastName = worker.LastName,
                Position = worker.Position,
                Salary = worker.Salary,
                HireDate = worker.HireDate,
                PhoneNumber = worker.PhoneNumber
            };

            return View(vm);
        }

 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var worker = new Worker { Id = id };

            _context.Workers.Remove(worker);
   
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}