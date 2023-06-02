using System;
using System.Collections.Generic;
using System.Linq;




namespace Секреты
{
	/// <summary>
	/// Группа
	/// </summary>
	public
	partial
	class
	Группа
	{
		/// <summary>
		/// Id Группы
		/// </summary>
		public Guid Id { get; set; }




		/// <summary>
		/// Имя Группы
		/// </summary>
		public string Имя { get; set; }




		/// <summary>
		/// Записи
		/// </summary>
		public List<Запись> Записи { get; set; }




		public Группа()
		{
			Записи = new List<Запись>();
		}




		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка Записей</param>
		public Группа(int Начальная_Ёмкость)
		{
			Записи = new List<Запись>(capacity: Начальная_Ёмкость);
		}
	}
}
