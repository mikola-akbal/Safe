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
		Сущности.Данные
		Неизменённые_Данные
		{ get; set; }




		/// <summary>
		/// Изменяемые Данные - те, в которые вносятся изменения
		/// </summary>
		public
		static
		Сущности.Данные
		Изменяемые_Данные
		{ get; set; }




		/// <summary>
		/// Неизменённый Пароль - тот, который открывает Хранилище
		/// </summary>
		public
		static
		string
		Неизменённый_Пароль
		{ get; set; }




		/// <summary>
		/// Изменяемый Пароль - тот, который изменяется
		/// </summary>
		public
		static
		string
		Изменяемый_Пароль
		{ get; set; }
	}
}
