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
		/// Данные
		/// </summary>
		public
		static
		partial
		class
		Данные
		{
			/// <summary>
			/// Неизменённые Данные - те, что находятся в Файле Сейфа
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равны null
			/// </remarks>
			public
			static
			Сущности.Данные
			Неизменённые
			{ get; set; } =
			new
			Сущности.Данные();




			/// <summary>
			/// Изменяемые Данные - те, в которые вносятся изменения
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равны null
			/// </remarks>
			public
			static
			Сущности.Данные
			Изменяемые
			{ get; set; } =
			new
			Сущности.Данные();
		}
	}
}
