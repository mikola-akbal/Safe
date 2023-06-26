using System;
using System.Collections.Generic;




namespace Сейф.Версия_4
{
	/// <summary>
	/// Папка
	/// </summary>
	public
	partial
	class
	Папка
	{
		/// <summary>
		/// Id Папки
		/// </summary>
		public Guid Id { get; set; }




		/// <summary>
		/// Имя Папки
		/// </summary>
		public string Имя { get; set; }




		/// <summary>
		/// Записи
		/// </summary>
		public List<Запись> Записи { get; set; }




		public
		Папка()
		{
			Записи = new List<Запись>();
		}




		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка Записей</param>
		public
		Папка(int Начальная_Ёмкость)
		{
			Записи = new List<Запись>(capacity: Начальная_Ёмкость);
		}
	}
}
