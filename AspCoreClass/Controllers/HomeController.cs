using System.Diagnostics;
using AspCoreClass.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreClass.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 首頁使用的 Action 方法
        /// </summary>
        /// <returns></returns>
        /// HttpGet 是預設值
        /// GET Home/Index
        [HttpGet]
		public IActionResult Index()
        {
            return View(); // Index.cshtml
		}

        // GET Home/Index
		[HttpPost]
		public IActionResult Index(int n)
		{
			return View(); // Index.cshtml
		}

		// POST Home/Index
		public IActionResult Privacy()
        {
            //int x = 0;
            //int y = 5;
			//int z = y / x;
            return View(); // 預設值: Privacy.cshtml
		}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
