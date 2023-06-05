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
		/// Папки, которые содержит эта папка
		/// </summary>
		public
		List<Папка>
		Папки
		{ get; set; }




		/// <summary>
		/// Записи, которые содержит эта папка
		/// </summary>
		public
		List<Запись>
		Записи
		{ get; set; }
	}
}
