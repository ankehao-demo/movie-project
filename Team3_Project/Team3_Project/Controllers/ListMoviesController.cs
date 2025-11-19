using Microsoft.AspNetCore.Mvc;

namespace Team3_Project.Controllers {
	[ApiController]
	[Route("api/[controller]")]
	public class ListMoviesController : ControllerBase {
		// GET api/<controller>
		[HttpGet]
		public System.Object Get() {
			return this.NotFound();
		}
		// GET api/<controller>/5
		[HttpGet("{id}")]
		public System.Object Get(System.Int32 id) {
			Databases.memdixyp_film.list list = Databases.memdixyp_film.list.get_list_by_id(id);
			if (list.identifier.value == 0 || list.hidden.value == true) {
				return this.NotFound(); // The list doesn't exist or is hidden, so a not found response is given
			}
			return Databases.memdixyp_film.view_list.show_movie_list(new Databases.type.Int32(id));
		}
		// POST api/<controller>
		[HttpPost]
		public void Post([FromBody]System.String value) {
		}
		// PUT api/<controller>/5
		[HttpPut("{id}")]
		public void Put(System.Int32 id , [FromBody]System.String value) {
		}
		// DELETE api/<controller>/5
		[HttpDelete("{id}")]
		public void Delete(System.Int32 id) {
		}
	}
}
