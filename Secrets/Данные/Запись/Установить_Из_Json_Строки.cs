using System;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Запись
	{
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
			Генерирование_Пароля = запись.Генерирование_Пароля;
		}
	}
}
