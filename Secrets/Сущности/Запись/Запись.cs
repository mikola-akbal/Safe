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
		/// Комментарий Записи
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
		/// Строковые Секреты
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Строковый_Секрет>
		Строковые_Секреты
		{ get; set; } =
		new List<Строковый_Секрет>(capacity: 0);




		/// <summary>
		/// Файловые Секреты
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		List<Файловый_Секрет>
		Файловые_Секреты
		{ get; set; } =
		new List<Файловый_Секрет>(capacity: 0);
	}
}
