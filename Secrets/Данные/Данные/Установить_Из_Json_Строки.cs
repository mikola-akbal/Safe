using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Данные
	{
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
	}
}
