namespace Blazorify.JavaScript.Abstraction {
	public interface Text : CharacterData {
		#region Properties

		string wholeText { get; }
		Text previousElementSibling { get; }
		Text nextElementSibling { get; }

		// Skipped properties inherited from CharacterData:
		// - data
		// - length

		#endregion

		#region Methods

		Text splitText(int offset);

		// Skipped methods inherited from CharacterData:
		// - appendData
		// - deleteData
		// - insertData
		// - replaceData
		// - substringData

		#endregion

		#region Events

		// Text does not have specific events.

		// Skipped events inherited from CharacterData:
		// - None

		#endregion
	}
}
