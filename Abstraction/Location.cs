namespace Blazorify.JavaScript.Abstraction {
	public interface Location {
		#region Properties

		string href { get; set; }
		string protocol { get; }
		string host { get; }
		string hostname { get; }
		string port { get; }
		string pathname { get; set; }
		string search { get; set; }
		string hash { get; set; }
		string origin { get; }

		#endregion

		#region Methods

		void assign(string url);
		void replace(string url);
		void reload();

		#endregion

		#region Events

		// Location does not have specific events.

		#endregion
	}

}
