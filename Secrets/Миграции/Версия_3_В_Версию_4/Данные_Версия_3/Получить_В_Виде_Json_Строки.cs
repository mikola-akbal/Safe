using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Секреты
{
	public static partial class Версия_3_В_Версию_4
	{
		public partial class Данные_Версия_3
		{
			/// <summary>
			/// Возвращает представление данных в виде JSON строки
			/// </summary>
			public string Получить_В_Виде_Json_Строки()
			{
				return JsonConvert.SerializeObject(this, Formatting.Indented);
			}
		}
	}
}
