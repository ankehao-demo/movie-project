using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class AvailableListViewController : Controller {
		// GET: AvailableListView
		public IActionResult AvailableLists() {
			return this.View();
		}
	}
}
