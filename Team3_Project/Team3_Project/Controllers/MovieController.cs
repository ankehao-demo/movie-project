using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class MovieController : Controller {
		// GET: Movie
		public IActionResult MoviePage(System.String id = "tt0000001") {
			Helpers.ODBAPI api = new Helpers.ODBAPI();
			System.String response = api.GetAPIinfo("i=" + id);
			Helpers.Watchable watchable = Newtonsoft.Json.JsonConvert.DeserializeObject<Helpers.Watchable>(response);
			this.ViewBag.json = watchable;
			var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
			this.ViewBag.list = Databases.memdixyp_film.list.list_by_user(userId);
			return this.View();
		}
	}
}
