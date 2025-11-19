using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	public class LoginController : Controller {
		// GET: Login
		public IActionResult Login() {
			return this.View();
		}
		public System.String CheckPassword() {
			Databases.type.String email = new Databases.type.String();
			Databases.type.String password = new Databases.type.String();
			email.form(this.Request.Query , "email");
			password.form(this.Request.Query , "password");
			System.String hash = new DatabaseAccess().getHash(password.value).ToString();
			Databases.memdixyp_film.user user = Databases.memdixyp_film.user.get_user_by_email(email.value);
			if (hash == user.password.value) {
				HttpContext.Session.SetInt32("UserId", user.identifier.value);
			}
			else {
				this.ViewBag.error = "Error password was incorrect or account does not exist! Please check your information and try again.";
				this.ViewBag.user = email.value;
			}
			return hash == user.password.value ? "Y" : "N";
		}

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            return this.View();
        }
    }
}
