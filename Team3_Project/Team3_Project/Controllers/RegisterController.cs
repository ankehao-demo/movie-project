using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class RegisterController : Controller {
		// GET: Register
		public IActionResult Register() {
			return this.View();
		}
		public System.String AddUser() {
			Databases.type.String email = new Databases.type.String();
			Databases.type.String displayname = new Databases.type.String();
			Databases.type.String password = new Databases.type.String();
			Databases.type.String confirmpassword = new Databases.type.String();
			email.form(this.Request.Query , "email");
			displayname.form(this.Request.Query , "displayname");
			password.form(this.Request.Query , "password");
			confirmpassword.form(this.Request.Query , "confirmpassword");
			System.String result = "N";
			if (password.value == confirmpassword.value && displayname.ToString() != System.String.Empty && email.value != System.String.Empty) {
				Databases.memdixyp_film.user.insert_individual(displayname.value , new DatabaseAccess().getHash(password.value).ToString() , email.value);
				result = "Y";
				this.ViewBag.registered = true;
			}
			return result;
		}
	}
}
