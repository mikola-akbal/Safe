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
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Папка>
		Корневые_Папки
		{ get; set; } =
		new List<Папка>(capacity: 0);




		/// <summary>
		/// Корневые Записи
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Запись>
		Корневые_Записи
		{ get; set; } =
		new List<Запись>(capacity: 0);
	}
}
