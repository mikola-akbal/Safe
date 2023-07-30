namespace Safe
{
	/// <summary>
	/// Словарь "Строка -> Количество вхождений"
	/// </summary>
	public
	partial
	class
	Словарь
	{
		/// <summary>
		/// Счётчик
		/// </summary>
		private
		class
		Счётчик
		{
			/// <summary>
			/// Количество вхождений
			/// </summary>
			public
			Int64
			Количество_Вхождений
			{ get; set; } =
			0;
		}




		/// <summary>
		/// Dictionary, на основе которого реализован Словарь
		/// </summary>
		private
		readonly
		Dictionary<string, Счётчик>
		Dictionary;




		public
		Словарь()
		{
			Dictionary =
			new Dictionary<string, Счётчик>();
		}




		public
		Словарь(int Начальная_Ёмкость)
		{
			Dictionary =
			new Dictionary<string, Счётчик>
			(
				capacity:	Начальная_Ёмкость
			);
		}
	}
}
