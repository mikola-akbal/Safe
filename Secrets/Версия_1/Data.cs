using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Секреты.Версия_1
{
	/// <summary>
	/// Данные
	/// </summary>
	public static class Data
	{
		/// <summary>
		/// Время последнего сохранения
		/// </summary>
		public static DateTime? LastSave { get; set; }

		/// <summary>
		/// Список записей
		/// </summary>
		public static List<Entry> Entries { get; set; }

		/// <summary>
		/// НЕстатический класс с полями, такими же как у Data - для использования с JsonConvert
		/// </summary>
		private class NonStaticData
		{
			public DateTime? LastSave { get; set; }
			public List<Entry> Entries { get; set; }
		}

		/// <summary>
		/// Возвращает представление данных в виде JSON строки
		/// </summary>
		public static string GetJson()
		{
			// Создаём НЕстатический класс и копируем в него свойства
			var NonStaticData = new NonStaticData();
			NonStaticData.LastSave = LastSave;
			NonStaticData.Entries = Entries;

			// Преобразуем в JSON строку
			return JsonConvert.SerializeObject(NonStaticData, Formatting.Indented);
		}

		/// <summary>
		/// Устанавливает данные из JSON строки
		/// </summary>
		public static void SetJson(string Json)
		{
			// Преобразуем JSON строку в объект NonStaticData
			var NonStaticData = JsonConvert.DeserializeObject<NonStaticData>(Json);

			// Устанавливаем статические члены
			LastSave = NonStaticData.LastSave;
			Entries = NonStaticData.Entries;
		}
	}
}
