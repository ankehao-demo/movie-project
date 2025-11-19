namespace Team3_Project.Databases.type {
	public abstract class abstraction : superclass {
		private static System.String[] GetValues(System.Collections.Specialized.NameValueCollection NameValueCollection , System.String name) {
			System.String[] GetValues = NameValueCollection.GetValues(name);
			System.String value = GetValues != null && GetValues.Length >= 1 ? GetValues[0] : System.String.Empty;
			System.String[] values = value.Split(',');
			return values.Length > 0 ? values : new System.String[] { System.String.Empty };
		}
		
		private static System.String[] GetValues(Microsoft.AspNetCore.Http.IQueryCollection QueryCollection , System.String name) {
			if (QueryCollection.TryGetValue(name, out var values)) {
				System.String value = values.Count >= 1 ? values[0] : System.String.Empty;
				System.String[] splitValues = value.Split(',');
				return splitValues.Length > 0 ? splitValues : new System.String[] { System.String.Empty };
			}
			return new System.String[] { System.String.Empty };
		}
		
		public abstract void cast(System.Object Object);
		public abstract System.Boolean parse(System.String text);
		
		public void form(System.Collections.Specialized.NameValueCollection NameValueCollection , System.String name) {
			System.String[] GetValues = NameValueCollection.GetValues(name);
			this.parse(GetValues != null && GetValues.Length >= 1 ? GetValues[0] : System.String.Empty);
		}
		
		public void form(Microsoft.AspNetCore.Http.IQueryCollection QueryCollection , System.String name) {
			if (QueryCollection.TryGetValue(name, out var values)) {
				this.parse(values.Count >= 1 ? values[0] : System.String.Empty);
			} else {
				this.parse(System.String.Empty);
			}
		}
		
		public static System.Collections.Generic.List<superclass> form(constructor constructor , System.Object[] initialize) {
			System.String name;
			try {
				name = (System.String) initialize[1];
			}
			catch {
				throw new System.ArgumentException();
			}
			
			System.Collections.Generic.List<superclass> list = new System.Collections.Generic.List<superclass>();
			System.String[] values;
			
			if (initialize[0] is Microsoft.AspNetCore.Http.IQueryCollection queryCollection) {
				values = GetValues(queryCollection, name);
			}
			else if (initialize[0] is System.Collections.Specialized.NameValueCollection nameValueCollection) {
				values = GetValues(nameValueCollection, name);
			}
			else {
				throw new System.ArgumentException();
			}
			
			foreach (System.String value in values) {
				abstraction item = (abstraction) constructor.Invoke();
				item.parse(value);
				list.Add(item);
			}
			return list;
		}
	}
}
