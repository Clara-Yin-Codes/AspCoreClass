using CustomerWebSite.Models;
using CustomerWebSite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Diagnostics;

namespace CustomerWebSite.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		NorthwindContext _context;

		public HomeController(ILogger<HomeController> logger, NorthwindContext context)
		{
			_logger = logger;
			_context = context;
		}

		public IActionResult Index()
		{
			// 類似Foreach的語法，將客戶資料中的國家欄位取出，並建立下拉選單
			ViewBag.CustomerCountry = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
			//ViewData["CustomerCountry"] = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
			ViewBag.Script = $"alert('客戶人數:{_context.Customers.Count()}')";
			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}

		public IActionResult Customers()
		{
			NorthwindContext db = new NorthwindContext(); // 使用依賴注入的方式取得資料庫上下文
			return View(db.Customers); // Customers.cshtml
		}

		// GET : /Home/Contact
		[HttpGet] // 預設為 GET 方法
		public IActionResult Contact() {
			return View();
		}

		// Post : /Home/Contact
		[HttpPost]
		[ValidateAntiForgeryToken]       // 防止跨站請求偽造攻擊
										 //public IActionResult Contact([Bind("Name","Email","Phone")]ContactViewModel cvm) // 明列所有可以接收的欄位
		public IActionResult Contact(IFormCollection coll)
		{
			// 寫入資料庫
			TempData["Message"] = "成功!";
			if (ModelState.IsValid) {
				//如果server 端驗證通過
				return RedirectToAction("Index", "Home");
			}
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
