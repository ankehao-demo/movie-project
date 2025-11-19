using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class LandingController : Controller {
		// GET: Landing
		public IActionResult Index() {
			return this.View();
		}
	}
}
