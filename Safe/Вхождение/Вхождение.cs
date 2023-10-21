namespace
Safe
{
	/// <summary>
	/// Вхождение Строки
	/// </summary>
	public
	class
	Вхождение
	{
		/// <summary>
		/// Строка
		/// </summary>
		public
		string
		Строка
		{ get; set; } =
		String.Empty;




		/// <summary>
		/// Количество Вхождений
		/// </summary>
		public
		Int64
		Количество
		{ get; set; } =
		0;




		/// <summary>
		/// Частота Вхождения - отношение Количества Вхождений этой Строки к общему Количеству Вхождений
		/// </summary>
		public
		double
		Частота
		{ get; set; } =
		0;
	}
}
