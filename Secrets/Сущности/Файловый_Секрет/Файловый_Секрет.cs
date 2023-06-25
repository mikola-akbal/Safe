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
		/// Имя Файла
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равно null
		/// </remarks>
		public
		string
		Имя_Файла
		{ get; set; } =
		String.Empty;




		/// <summary>
		/// Тело Файла
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равно null
		/// </remarks>
		public
		byte[]
		Тело_Файла
		{ get; set; } =
		new byte[0];




		/// <summary>
		/// Комментарий Файлового Секрета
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
	}
}
