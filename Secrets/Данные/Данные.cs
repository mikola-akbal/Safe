namespace Секреты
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
		/// Неизменённые Данные - те, что находятся в Хранилище
		/// </summary>
		public
		static
		partial
		class
		Неизменённые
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
		/// Изменяемые Данные - те, в которые вносятся изменения
		/// </summary>
		public
		static
		partial
		class
		Изменяемые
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
		/// Отображаемые Данные - те, которые выводятся в форму
		/// </summary>
		/// 
		/// <remarks>
		/// Подмножество Изменяемых Данных - результат применения фильтра
		/// </remarks>
		public
		static
		partial
		class
		Отображаемые
		{
			/// <summary>
			/// Отображаемые Данные - те, которые выводятся в форму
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
