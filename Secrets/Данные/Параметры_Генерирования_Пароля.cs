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
		/// 
		/// <remarks>
		/// 80 случайных знаков достаточно
		/// 95 знаков алфавита ^ 80 = 1.7 * 10^158 - вариаций больше, чем в 512-ти битах
		/// </remarks>
		[JsonProperty("Length")]
		public int Длина { get; set; } = 80;




		/// Как правило используемые по умолчанию включены

		/// <summary>
		/// Большие латинские
		/// </summary>
		[JsonProperty("Latin_Upper")]
		public bool Большие_Латинские { get; set; } = true;

		/// <summary>
		/// Маленькие латинские
		/// </summary>
		[JsonProperty("Latin_Lower")]
		public bool Маленькие_Латинские { get; set; } = true;

		/// <summary>
		/// Числа
		/// </summary>
		[JsonProperty("Numbers")]
		public bool Числа { get; set; } = true;

		/// <summary>
		/// Подчёркивание
		/// </summary>
		[JsonProperty("Underline")]
		public bool Подчёркивание { get; set; } = true;

		/// <summary>
		/// Специальные
		/// </summary>
		[JsonProperty("Special")]
		public bool Специальные { get; set; } = true;




		/// Проблемные по умолчанию отключены

		/// <summary>
		/// Двойная кавычка
		/// </summary>
		[JsonProperty("Double_Quote")]
		public bool Двойная_Кавычка { get; set; } = false;

		/// <summary>
		/// Одинарная кавычка
		/// </summary>
		[JsonProperty("Single_Quote")]
		public bool Одинарная_Кавычка { get; set; } = false;

		/// <summary>
		/// Обратный слэш
		/// </summary>
		[JsonProperty("Back_Slash")]
		public bool Обратный_Слэш { get; set; } = false;




		/// <summary>
		/// Проверяет одинаковы ли параметры генерирования пароля
		/// </summary>
		public bool Одинаковые(Параметры_Генерирования_Пароля Сравниваемые)
		{
			if ((Длина != Сравниваемые.Длина) ||

				(Большие_Латинские != Сравниваемые.Большие_Латинские) ||
				(Маленькие_Латинские != Сравниваемые.Маленькие_Латинские) ||
				(Числа != Сравниваемые.Числа) ||
				(Подчёркивание != Сравниваемые.Подчёркивание) ||
				(Специальные != Сравниваемые.Специальные) ||

				(Двойная_Кавычка != Сравниваемые.Двойная_Кавычка) ||
				(Одинарная_Кавычка != Сравниваемые.Одинарная_Кавычка) ||
				(Обратный_Слэш != Сравниваемые.Обратный_Слэш))
			{
				return false;
			}

			return true;
		}
	}
}
