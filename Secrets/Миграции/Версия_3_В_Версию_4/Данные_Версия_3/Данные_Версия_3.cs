using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Секреты
{
	public static partial class Версия_3_В_Версию_4
	{
		/// <summary>
		/// Данные_Версия_3
		/// </summary>
		public partial class Данные_Версия_3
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
			public List<Группа> Группы { get; set; }




			public Данные_Версия_3()
			{
				Группы = new List<Группа>();
			}




			/// <param name="Начальная_Ёмкость">Начальная ёмкость списка Групп</param>
			public Данные_Версия_3(int Начальная_Ёмкость)
			{
				Группы = new List<Группа>(capacity: Начальная_Ёмкость);
			}
		}
	}
}
