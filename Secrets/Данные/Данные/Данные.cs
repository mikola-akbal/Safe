using System;
using System.Collections.Generic;




namespace Секреты
{
	/// <summary>
	/// Данные
	/// </summary>
	public
	partial
	class
	Данные
	{
		/// <summary>
		/// Время последнего сохранения - UTC
		/// </summary>
		public DateTime Последнее_Сохранение { get; set; }




		/// <summary>
		/// Группы
		/// </summary>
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
