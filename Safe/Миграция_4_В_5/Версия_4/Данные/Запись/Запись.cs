using System;




namespace Сейф.Версия_4
{
	/// <summary>
	/// Запись
	/// </summary>
	public
	partial
	class
	Запись
	{
		/// <summary>
		/// Id Записи
		/// </summary>
		public Guid Id { get; set; }




		/// <summary>
		/// Имя Записи
		/// </summary>
		public string Имя { get; set; }




		/// <summary>
		/// Логин
		/// </summary>
		public string Логин { get; set; }




		/// <summary>
		/// Пароль
		/// </summary>
		public string Пароль { get; set; }




		/// <summary>
		/// Электронная почта
		/// </summary>
		public string Email { get; set; }




		/// <summary>
		/// Телефон
		/// </summary>
		public string Телефон { get; set; }




		/// <summary>
		/// Серийный номер
		/// </summary>
		public string Серийный_Номер { get; set; }




		/// <summary>
		/// URL
		/// </summary>
		public string URL { get; set; }




		/// <summary>
		/// Информация
		/// </summary>
		public string Информация { get; set; }




		/// <summary>
		/// Параметры генерирования пароля
		/// </summary>
		public Генерирование_Пароля Генерирование_Пароля { get; set; } = new Генерирование_Пароля();
	}
}
