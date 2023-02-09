using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Секреты
{
	public static partial class Версия_3_В_Версию_4
	{
		public partial class Данные_Версия_3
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
}
