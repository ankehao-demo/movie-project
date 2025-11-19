using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class ViewListController : Controller {
		// GET: ViewList
		public IActionResult ViewList(System.String id = "0") {
			Databases.type.Int32 list_identifier = new Databases.type.Int32(0);
			Databases.type.Int32 UserId = new Databases.type.Int32(0);
			list_identifier.parse(id);
			var sessionUserId = HttpContext.Session.GetInt32("UserId");
			if (sessionUserId.HasValue) {
				UserId.cast(sessionUserId.Value);
			}
			Databases.memdixyp_film.list list = Databases.memdixyp_film.list.get_list_by_id(list_identifier.value);
			Databases.memdixyp_film.view_list[] view_list = Databases.memdixyp_film.view_list.show_movie_list(list_identifier);
			Databases.memdixyp_film.user user = Databases.memdixyp_film.user.get_user_by_id(list.user.value);
			this.ViewBag.user = user;
			this.ViewBag.list = list;
			this.ViewBag.view_list = view_list;
			this.ViewBag.can_manage = list.user.value == UserId.value && UserId.value != 0;
			return this.View();
		}
		public System.String AddList() {
			var nameValueCollection = new System.Collections.Specialized.NameValueCollection();
			foreach (var key in this.Request.Query.Keys) {
				nameValueCollection.Add(key, this.Request.Query[key].ToString());
			}
			Databases.memdixyp_film.list_movie.insert_individual(nameValueCollection);
			Databases.memdixyp_film.posters.insert_MoviePage(nameValueCollection);
			return "Movie probably added!";
		}
		public System.String MakeList() {
			var nameValueCollection = new System.Collections.Specialized.NameValueCollection();
			foreach (var key in this.Request.Query.Keys) {
				nameValueCollection.Add(key, this.Request.Query[key].ToString());
			}
			Databases.memdixyp_film.list.insert_individual(nameValueCollection);
			return "Please reload the page.";
		}
	}
}
