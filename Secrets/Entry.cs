namespace Secrets
{
	/// <summary>
	/// Элемент хранилища паролей
	/// </summary>
	public class Entry
	{
		// Guid
		public string Id { get; set; }

		public string Name { get; set; }

		public string URL { get; set; }

		public string Login { get; set; }

		public string Password { get; set; }

		public string Email { get; set; }

		public string Serial { get; set; }

		public string Phone { get; set; }

		public string Info { get; set; }

		public GeneratePasswordParameters GeneratePasswordParameters { get; set; }
	}

	/// <summary>
	/// Параметры генерирования паролей
	/// </summary>
	public class GeneratePasswordParameters
	{
		public int Length { get; set; }

		public bool LatinUpper { get; set; }

		public bool LatinLower { get; set; }

		public bool Numbers { get; set; }

		public bool Underline { get; set; }

		public bool Special { get; set; }

		public bool DoubleQuote { get; set; }

		public bool SingleQuote { get; set; }

		public bool BackSlash { get; set; }
	}
}
