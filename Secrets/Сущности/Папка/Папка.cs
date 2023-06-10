using System;
using System.Collections.Generic;




namespace Секреты.Сущности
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
		public
		Guid
		Id
		{ get; set; }




		/// <summary>
		/// Имя Папки
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равно null
		/// </remarks>
		public
		string
		Имя
		{ get; set; } =
		String.Empty;




		/// <summary>
		/// Комментарий Папки
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равен null
		/// </remarks>
		public
		string
		Комментарий
		{ get; set; } =
		String.Empty;




		/// <summary>
		/// Вложенные Папки
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Папка>
		Вложенные_Папки
		{ get; set; } =
		new List<Папка>(capacity: 0);




		/// <summary>
		/// Вложенные Записи
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Запись>
		Вложенные_Записи
		{ get; set; } =
		new List<Запись>(capacity: 0);
	}
}
