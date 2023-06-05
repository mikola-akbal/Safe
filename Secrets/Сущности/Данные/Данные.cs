using System;
using System.Collections.Generic;




namespace Секреты.Сущности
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
		/// Время сохранения - UTC
		/// </summary>
		public
		DateTime
		Время_Сохранения
		{ get; set; }




		/// <summary>
		/// Корневые Папки
		/// </summary>
		public
		List<Папка>
		Корневые_Папки
		{ get; set; }




		/// <summary>
		/// Корневые Записи
		/// </summary>
		public
		List<Запись>
		Корневые_Записи
		{ get; set; }
	}
}
