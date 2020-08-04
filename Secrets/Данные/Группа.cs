using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Группа
	/// </summary>
	public class Группа
	{
		/// <summary>
		/// Id группы
		/// </summary>
		[JsonProperty("Id")]
		public Guid Id { get; set; }

		/// <summary>
		/// Имя группы
		/// </summary>
		[JsonProperty("Name")]
		public string Имя { get; set; }

		/// <summary>
		/// Записи
		/// </summary>
		[JsonProperty("Entries")]
		public List<Запись> Записи { get; set; } = new List<Запись>();




		/// <summary>
		/// Проверяет одинаковы ли группы
		/// </summary>
		public bool Одинаковая(Группа Сравниваемая)
		{
			if ((Id != Сравниваемая.Id) ||
				(Имя != Сравниваемая.Имя))
			{
				return false;
			}

			if (Записи.Count != Сравниваемая.Записи.Count)
			{
				return false;
			}

			foreach (var Запись in Записи)
			{
				var Сравниваемая_Запись = Сравниваемая.Записи.Where(p => p.Id == Запись.Id).FirstOrDefault();

				if (Сравниваемая_Запись == null)
				{
					return false;
				}

				if (!Запись.Одинаковая(Сравниваемая_Запись))
				{
					return false;
				}
			}

			return true;
		}




		public void Сортировать_По_Алфавиту()
		{
			Записи.Sort(Сортировка_По_Алфавиту);
		}

		private static int Сортировка_По_Алфавиту(Запись Первая, Запись Вторая)
		{
			return string.Compare(Первая.Имя, Вторая.Имя, ignoreCase: true);
		}




		/// <summary>
		/// Возвращает представление Группы в виде JSON строки
		/// </summary>
		public string Получить_В_Виде_Json_Строки()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}

		/// <summary>
		/// Устанавливает поля Группы из JSON строки
		/// </summary>
		public void Установить_Из_Json_Строки(string Json_Строка)
		{
			var группа = JsonConvert.DeserializeObject<Группа>(Json_Строка);

			Id = группа.Id;
			Имя = группа.Имя;
			Записи = группа.Записи;
		}
	}
}
