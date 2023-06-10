using System;




namespace Секреты.Сущности
{
	/// <summary>
	/// Строковый Секрет
	/// </summary>
	public
	partial
	class
	Строковый_Секрет
	{
		/// <summary>
		/// Id Строкового Секрета
		/// </summary>
		public
		Guid
		Id
		{ get; set; }




		/// <summary>
		/// Имя Строкового Секрета
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равно null
		/// </remarks>
		public
		string
		Имя
		{ get; set; } =
		"";




		/// <summary>
		/// Значение Строкового Секрета
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равно null
		/// </remarks>
		public
		string
		Значение
		{ get; set; } =
		"";




		/// <summary>
		/// Генерирование Пароля, связанное со Значением Строкового Секрета
		/// </summary>
		/// 
		/// <remarks>
		/// Может быть равно null - опционально, может отсутствовать
		/// </remarks>
		public
		Генерирование_Пароля
		Генерирование_Пароля
		{ get; set; }




		/// <summary>
		/// Комментарий Строкового Секрета
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равен null
		/// </remarks>
		public
		string
		Комментарий
		{ get; set; } =
		"";
	}
}
