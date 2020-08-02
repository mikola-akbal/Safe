using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Данные
	/// </summary>
	public class Данные
	{
		/// <summary>
		/// Время последнего сохранения
		/// </summary>
		[JsonProperty("Last_Save")]
		public DateTime Последнее_Сохранение { get; set; }

		/// <summary>
		/// Группы
		/// </summary>
		[JsonProperty("Groups")]
		public List<Группа> Группы { get; set; } = new List<Группа>();




		/// <summary>
		/// Возвращает представление данных в виде JSON строки
		/// </summary>
		public string Получить_В_Виде_Json_Строки()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}

		/// <summary>
		/// Устанавливает данные из JSON строки
		/// </summary>
		public void Установить_Из_Json_Строки(string Json_Строка)
		{
			var данные = JsonConvert.DeserializeObject<Данные>(Json_Строка);

			Последнее_Сохранение = данные.Последнее_Сохранение;
			Группы = данные.Группы;
		}
	}
}
