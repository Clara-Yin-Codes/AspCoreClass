using Microsoft.AspNetCore.Mvc;

namespace AspCoreClass.Controllers
{
	public class FuenController : Controller
	{
		public IActionResult Index() // Action 函式
		{
			return View();             // Index.cshtml
		}
	}
}
