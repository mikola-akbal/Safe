using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Секреты
{
	/// <summary>
	/// Группа
	/// </summary>
	public partial class Группа
	{
		/// <summary>
		/// Id Группы
		/// </summary>
		[JsonProperty("Id")]
		public Guid Id { get; set; }




		/// <summary>
		/// Имя Группы
		/// </summary>
		[JsonProperty("Name")]
		public string Имя { get; set; }




		/// <summary>
		/// Записи
		/// </summary>
		[JsonProperty("Entries")]
		public List<Запись> Записи { get; set; }




		public Группа()
		{
			Записи = new List<Запись>();
		}




		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка записей</param>
		public Группа(int Начальная_Ёмкость)
		{
			Записи = new List<Запись>(capacity: Начальная_Ёмкость);
		}
	}
}
