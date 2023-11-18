namespace
Safe
{
	public
	static
	partial
	class
	Workset
	{
		/// <summary>
		/// Пароль
		/// </summary>
		public
		static
		partial
		class
		Пароль
		{
			/// <summary>
			/// Неизменённый Пароль - тот, который открывает Файл Сейфа
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равен null
			/// </remarks>
			public
			static
			string
			Неизменённый
			{ get; set; } =
			String.Empty;




			/// <summary>
			/// Изменяемый Пароль - тот, который изменяется
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равен null
			/// </remarks>
			public
			static
			string
			Изменяемый
			{ get; set; } =
			String.Empty;
		}
	}
}
