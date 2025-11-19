namespace Team3_Project.Helpers {
	public class ODBAPI {
		private static readonly System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
		
		public System.String GetAPIinfo(System.String apiString) {
			System.String urlAddress = "http://www.omdbapi.com/?apikey=61c1a60f&" + apiString + "&plot=full";
			try {
				var response = httpClient.GetAsync(urlAddress).Result;
				if (response.IsSuccessStatusCode) {
					System.String data = response.Content.ReadAsStringAsync().Result;
					return data;
				}
			}
			catch {
				return null;
			}
			return null;
		}
		public void ParseSearch(System.Collections.Generic.List<Watchable> list , System.String response) {
			System.Boolean inResults = false;
			System.String item = "";
			foreach (System.Char c in response) {
				if (c.Equals('[')) {
					inResults = true;
					continue;
				}
				if (c.Equals(']')) {
					inResults = false;
				}
				if (inResults) {
					if (!(c.Equals(',') && item.Equals(""))) {
						item = item + c;
						if (c.Equals('}')) {
							list.Add(Newtonsoft.Json.JsonConvert.DeserializeObject<Watchable>(item));
							item = "";
						}
					}
				}
			}
		}
	}
}
