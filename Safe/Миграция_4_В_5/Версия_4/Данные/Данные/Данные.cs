using System;
using System.Collections.Generic;




namespace Сейф.Версия_4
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
		/// Папки
		/// </summary>
		public List<Папка> Папки { get; set; }




		public
		Данные()
		{
			Папки = new List<Папка>();
		}




		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка Папок</param>
		public
		Данные(int Начальная_Ёмкость)
		{
			Папки = new List<Папка>(capacity: Начальная_Ёмкость);
		}
	}
}
