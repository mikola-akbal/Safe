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
		/// Время последнего сохранения
		/// </summary>
		[JsonProperty("Last_Save")]
		public DateTime Последнее_Сохранение { get; set; }

		/// <summary>
		/// Группы
		/// </summary>
		[JsonProperty("Groups")]
		public List<Группа> Группы { get; set; } = new List<Группа>();
	}
}
