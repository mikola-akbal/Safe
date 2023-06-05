using System;




namespace Секреты.Сущности
{
	/// <summary>
	/// Файловый Секрет
	/// </summary>
	public
	partial
	class
	Файловый_Секрет
	{
		/// <summary>
		/// Id Файлового Секрета
		/// </summary>
		public
		Guid
		Id
		{ get; set; }




		/// <summary>
		/// Имя Файлового Секрета
		/// </summary>
		public
		string
		Имя
		{ get; set; }




		/// <summary>
		/// Значение Файлового Секрета
		/// </summary>
		public
		byte[]
		Значение
		{ get; set; }




		/// <summary>
		/// Комментарий Файлового Секрета
		/// </summary>
		public
		string
		Комментарий
		{ get; set; }
	}
}
