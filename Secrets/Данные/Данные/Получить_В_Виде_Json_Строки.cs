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
		/// Возвращает представление данных в виде JSON строки
		/// </summary>
		public string Получить_В_Виде_Json_Строки()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}
	}
}
