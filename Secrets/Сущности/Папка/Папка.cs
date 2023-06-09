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
		public
		string
		Имя
		{ get; set; }




		/// <summary>
		/// Комментарий Папки
		/// </summary>
		public
		string
		Комментарий
		{ get; set; }




		/// <summary>
		/// Вложенные Папки
		/// </summary>
		public
		List<Папка>
		Вложенные_Папки
		{ get; set; }




		/// <summary>
		/// Вложенные Записи
		/// </summary>
		public
		List<Запись>
		Вложенные_Записи
		{ get; set; }
	}
}
