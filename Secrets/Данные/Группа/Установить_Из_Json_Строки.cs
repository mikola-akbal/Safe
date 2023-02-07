using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Группа
	{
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
