namespace
Safe.Сущности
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
		String.Empty;




		/// <summary>
		/// Видимость (Значения) Строкового Секрета
		/// </summary>
		public
		bool
		Видимость
		{ get; set; } =
		false;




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
		String.Empty;




		/// <summary>
		/// Параметры Генерирования Пароля, связанные со Значением Строкового Секрета
		/// </summary>
		/// 
		/// <remarks>
		/// Могут быть равны null - опционально, могут отсутствовать
		/// </remarks>
		public
		Параметры_Генерирования_Пароля
		Параметры_Генерирования_Пароля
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
		String.Empty;
	}
}
