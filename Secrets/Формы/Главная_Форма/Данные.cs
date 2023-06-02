namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		/// <summary>
		/// Неизменённые Данные - те, что хранятся в файле
		/// </summary>
		private
		Данные
		Неизменённые_Данные { get; set; }




		/// <summary>
		/// Изменяемые Данные - те, в которые вносятся изменения
		/// </summary>
		private
		Данные
		Изменяемые_Данные { get; set; }




		/// <summary>
		/// Пароль
		/// </summary>
		private
		string
		Пароль { get; set; }




		/// <summary>
		/// Изменён ли Пароль
		/// </summary>
		private
		bool
		Пароль_Изменён { get; set; }
	}
}
