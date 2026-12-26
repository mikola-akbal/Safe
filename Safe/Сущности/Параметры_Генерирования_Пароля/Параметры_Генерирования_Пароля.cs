namespace
Safe.Сущности
{
	/// <summary>
	/// Параметры Генерирования Пароля
	/// </summary>
	public
	partial
	class
	Параметры_Генерирования_Пароля
	{
		/// <summary>
		/// Id Параметров Генерирования Пароля
		/// </summary>
		public
		Guid
		Id
		{ get; set; }




		/// <summary>
		/// Длина
		/// </summary>
		/// 
		/// <remarks>
		/// 80 случайных знаков достаточно.
		/// 95 знаков алфавита ^ 80 = 1.7 * 10^158 - вариаций больше, чем в 512-ти битах.
		/// </remarks>
		public
		Int32
		Длина
		{ get; set; } =
		80;




		/// Как правило используемые по умолчанию включены




		/// <summary>
		/// Большие латинские
		/// </summary>
		public
		bool
		Большие_Латинские
		{ get; set; } =
		true;




		/// <summary>
		/// Маленькие латинские
		/// </summary>
		public
		bool
		Маленькие_Латинские
		{ get; set; } =
		true;




		/// <summary>
		/// Числа
		/// </summary>
		public
		bool
		Числа
		{ get; set; } =
		true;




		/// Проблемные по умолчанию отключены




		/// <summary>
		/// Подчёркивание
		/// </summary>
		public
		bool
		Подчёркивание
		{ get; set; } =
		false;




		/// <summary>
		/// Специальные
		/// </summary>
		public
		bool
		Специальные
		{ get; set; } =
		false;




		/// <summary>
		/// Двойная кавычка
		/// </summary>
		public
		bool
		Двойная_Кавычка
		{ get; set; } =
		false;




		/// <summary>
		/// Одинарная кавычка
		/// </summary>
		public
		bool
		Одинарная_Кавычка
		{ get; set; } =
		false;




		/// <summary>
		/// Обратный слэш
		/// </summary>
		public
		bool
		Обратный_Слэш
		{ get; set; } =
		false;
	}
}
