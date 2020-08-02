using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Параметры генерирования пароля
	/// </summary>
	public class Параметры_Генерирования_Пароля
	{
		/// <summary>
		/// Длина
		/// </summary>
		[JsonProperty("Length")]
		public int Длина { get; set; }

		/// <summary>
		/// Большие латинские
		/// </summary>
		[JsonProperty("Latin_Upper")]
		public bool Большие_Латинские { get; set; }

		/// <summary>
		/// Маленькие латинские
		/// </summary>
		[JsonProperty("Latin_Lower")]
		public bool Маленькие_Латинские { get; set; }

		/// <summary>
		/// Числа
		/// </summary>
		[JsonProperty("Numbers")]
		public bool Числа { get; set; }

		/// <summary>
		/// Подчёркивание
		/// </summary>
		[JsonProperty("Underline")]
		public bool Подчёркивание { get; set; }

		/// <summary>
		/// Специальные
		/// </summary>
		[JsonProperty("Special")]
		public bool Специальные { get; set; }

		/// <summary>
		/// Двойная кавычка
		/// </summary>
		[JsonProperty("Double_Quote")]
		public bool Двойная_Кавычка { get; set; }

		/// <summary>
		/// Одинарная кавычка
		/// </summary>
		[JsonProperty("Single_Quote")]
		public bool Одинарная_Кавычка { get; set; }

		/// <summary>
		/// Обратный слэш
		/// </summary>
		[JsonProperty("Back_Slash")]
		public bool Обратный_Слэш { get; set; }
	}
}
