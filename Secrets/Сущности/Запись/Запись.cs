using System;
using System.Collections.Generic;




namespace Секреты.Сущности
{
	/// <summary>
	/// Запись
	/// </summary>
	public
	partial
	class
	Запись
	{
		/// <summary>
		/// Id Записи
		/// </summary>
		public
		Guid
		Id
		{ get; set; }




		/// <summary>
		/// Имя Записи
		/// </summary>
		public
		string
		Имя
		{ get; set; }




		/// <summary>
		/// Комментарий Записи
		/// </summary>
		public
		string
		Комментарий
		{ get; set; }




		/// <summary>
		/// Строковые Секреты
		/// </summary>
		public
		List<Строковый_Секрет>
		Строковые_Секреты
		{ get; set; }




		/// <summary>
		/// Файловые Секреты
		/// </summary>
		public
		List<Файловый_Секрет>
		Файловые_Секреты
		{ get; set; }
	}
}
