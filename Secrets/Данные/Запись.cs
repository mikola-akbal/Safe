using System;
using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Запись
	/// </summary>
	public class Запись
	{
		/// <summary>
		/// Id Записи
		/// </summary>
		[JsonProperty("Id")]
		public Guid Id { get; set; }

		/// <summary>
		/// Имя Записи
		/// </summary>
		[JsonProperty("Name")]
		public string Имя { get; set; }

		/// <summary>
		/// URL
		/// </summary>
		[JsonProperty("URL")]
		public string URL { get; set; }

		/// <summary>
		/// Логин
		/// </summary>
		[JsonProperty("Login")]
		public string Логин { get; set; }

		/// <summary>
		/// Пароль
		/// </summary>
		[JsonProperty("Password")]
		public string Пароль { get; set; }

		/// <summary>
		/// Электронная почта
		/// </summary>
		[JsonProperty("Email")]
		public string Email { get; set; }

		/// <summary>
		/// Серийный номер
		/// </summary>
		[JsonProperty("Serial")]
		public string Серийный_Номер { get; set; }

		/// <summary>
		/// Телефон
		/// </summary>
		[JsonProperty("Phone")]
		public string Телефон { get; set; }

		/// <summary>
		/// Информация
		/// </summary>
		[JsonProperty("Information")]
		public string Информация { get; set; }

		/// <summary>
		/// Параметры генерирования пароля
		/// </summary>
		[JsonProperty("Generate_Password_Parameters")]
		public Параметры_Генерирования_Пароля Параметры_Генерирования_Пароля { get; set; } = new Параметры_Генерирования_Пароля();




		/// <summary>
		/// Проверяет одинаковы ли записи
		/// </summary>
		public bool Одинаковая(Запись Сравниваемая)
		{
			if ((Id != Сравниваемая.Id) ||
				(Имя != Сравниваемая.Имя) ||
				(Логин != Сравниваемая.Логин) ||
				(Email != Сравниваемая.Email) ||
				(Пароль != Сравниваемая.Пароль) ||
				(Телефон != Сравниваемая.Телефон) ||
				(Серийный_Номер != Сравниваемая.Серийный_Номер) ||
				(URL != Сравниваемая.URL) ||
				(Информация != Сравниваемая.Информация))
			{
				return false;
			}

			if (!Параметры_Генерирования_Пароля.Одинаковые(Сравниваемая.Параметры_Генерирования_Пароля))
			{
				return false;
			}

			return true;
		}




		/// <summary>
		/// Возвращает представление Записи в виде JSON строки
		/// </summary>
		public string Получить_В_Виде_Json_Строки()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}

		/// <summary>
		/// Устанавливает поля Записи из JSON строки
		/// </summary>
		public void Установить_Из_Json_Строки(string Json_Строка)
		{
			var запись = JsonConvert.DeserializeObject<Запись>(Json_Строка);

			Id = запись.Id;
			Имя = запись.Имя;
			URL = запись.URL;
			Логин = запись.Логин;
			Пароль = запись.Пароль;
			Email = запись.Email;
			Серийный_Номер = запись.Серийный_Номер;
			Телефон = запись.Телефон;
			Информация = запись.Информация;
			Параметры_Генерирования_Пароля = запись.Параметры_Генерирования_Пароля;
		}
	}
}
