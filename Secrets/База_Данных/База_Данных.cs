namespace Секреты
{
	/// <summary>
	/// База Данных
	/// </summary>
	public
	static
	partial
	class
	База_Данных
	{
		/// <summary>
		/// Неизменённая База Данных - та, что находится в Хранилище
		/// </summary>
		public
		static
		partial
		class
		Неизменённая
		{
			/// <summary>
			/// Неизменённые Данные - те, что находятся в Хранилище
			/// </summary>
			public
			static
			Сущности.Данные
			Данные
			{ get; set; }
		}




		/// <summary>
		/// Изменяемая База Данных - та, в которую вносятся изменения
		/// </summary>
		public
		static
		partial
		class
		Изменяемая
		{
			/// <summary>
			/// Изменяемые Данные - те, в которые вносятся изменения
			/// </summary>
			public
			static
			Сущности.Данные
			Данные
			{ get; set; }
		}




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
			/// Неизменённый Пароль - тот, который открывает Хранилище
			/// </summary>
			public
			static
			string
			Неизменённый
			{ get; set; }




			/// <summary>
			/// Изменяемый Пароль - тот, который изменяется
			/// </summary>
			public
			static
			string
			Изменяемый
			{ get; set; }
		}
	}
}
