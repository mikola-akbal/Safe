namespace Секреты.Версия_1
{
	/// <summary>
	/// Параметры генерирования пароля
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
