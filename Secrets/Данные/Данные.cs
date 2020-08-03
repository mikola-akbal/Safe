using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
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
		public bool Установить_Из_Json_Строки(string Json_Строка)
		{
			Данные Данные;

			try
			{
				Данные = JsonConvert.DeserializeObject<Данные>(Json_Строка);
			}

			catch (JsonSerializationException Исключение)
			{
				MessageBox.Show($"Ошибка преобразования Json строки в объект: \"{Исключение.Message}\"", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

				return false;
			}




			Последнее_Сохранение = Данные.Последнее_Сохранение;
			Группы = Данные.Группы;

			return true;
		}

		/// <summary>
		/// Проверяет одинаковы ли данные
		/// </summary>
		public bool Одинаковые(Данные Сравниваемые)
		{
			if (Последнее_Сохранение != Сравниваемые.Последнее_Сохранение)
			{
				return false;
			}

			if (Группы.Count != Сравниваемые.Группы.Count)
			{
				return false;
			}

			foreach (var Группа in Группы)
			{
				var Сравниваемая_Группа = Сравниваемые.Группы.Where(p => p.Id == Группа.Id).FirstOrDefault();

				if (Сравниваемая_Группа == null)
				{
					return false;
				}

				if (!Группа.Одинаковая(Сравниваемая_Группа))
				{
					return false;
				}
			}

			return true;
		}




		public void Сортировать_По_Алфавиту()
		{
			Группы.Sort(Сортировка_По_Алфавиту);

			foreach (var Группа in Группы)
			{
				Группа.Сортировать_По_Алфавиту();
			}
		}

		private static int Сортировка_По_Алфавиту(Группа Первая, Группа Вторая)
		{
			return string.Compare(Первая.Имя, Вторая.Имя, ignoreCase: true);
		}
	}
}
