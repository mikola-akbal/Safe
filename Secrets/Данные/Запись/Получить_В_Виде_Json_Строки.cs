using System;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Запись
	{
		/// <summary>
		/// Возвращает представление Записи в виде JSON строки
		/// </summary>
		public string Получить_В_Виде_Json_Строки()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}
	}
}
