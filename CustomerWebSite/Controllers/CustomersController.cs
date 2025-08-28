using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CustomerWebSite.Models;

namespace CustomerWebSite.Controllers
{
    public class CustomersController : Controller
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
			return View(_context.Customers);
			//return View(await _context.Customers.ToListAsync());
			//return View(await _context.Customers.ToArrayAsync()); // 也可以使用 ToArrayAsync() 方法
		}

		// GET: Customers/Details/5
		[Route("/Customer/Details/{CustomerId}")] // 使用路由屬性來定義 URL 路徑
		public async Task<IActionResult> Details(string CustomerId)
        {
            if (CustomerId == null)
            {
                return NotFound(); // 404 Not Found
			}

			// 使用 FirstOrDefaultAsync 方法查詢客戶資料
			var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == CustomerId);
            if (customer == null)
            {
                return NotFound();
            }

            var costomer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == CustomerId); // 使用 LINQ 查詢客戶資料
            if (costomer == null) { return NotFound(); } // 如果找不到客戶資料，返回 NotFound

			return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken] // 防止跨站請求偽造攻擊
								   // 非同步方法
		public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (ModelState.IsValid)
            {
				// 資料內容發動驗證後，將客戶資料新增到資料庫
				_context.Add(customer);
				//有非同步，就要用非同步的方式儲存資料
				await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string CustomerId)
        {
            if (CustomerId == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(CustomerId);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string CustomerId, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (CustomerId != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string CustomerId)
        {
            if (CustomerId == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == CustomerId);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string CustomerId)
        {
            var customer = await _context.Customers.FindAsync(CustomerId);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(string CustomerId)
        {
            return _context.Customers.Any(e => e.CustomerId == CustomerId);
        }
    }
}
