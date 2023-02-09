using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Данные
	/// </summary>
	public partial class Данные
	{
		/// <summary>
		/// Время последнего сохранения - UTC
		/// </summary>
		[JsonProperty("Last_Save")]
		public DateTime Последнее_Сохранение { get; set; }




		/// <summary>
		/// Группы
		/// </summary>
		[JsonProperty("Groups")]
		public List<Группа> Группы { get; set; }




		public Данные()
		{
			Группы = new List<Группа>();
		}




		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка Групп</param>
		public Данные(int Начальная_Ёмкость)
		{
			Группы = new List<Группа>(capacity: Начальная_Ёмкость);
		}
	}
}
