using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class ErrorPageController : Controller {
		// GET: ErrorPage
		public IActionResult ErrorPage() {
			return this.View();
		}
	}
}
