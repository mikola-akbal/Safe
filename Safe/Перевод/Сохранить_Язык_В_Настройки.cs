using Утилиты;




namespace
Safe
{
	public
	static
	partial
	class
	Перевод
	{
		/// <summary>
		/// Сохраняет выбранный язык в настройки приложения
		/// </summary>
		public
		static
		void
		Сохранить_Язык_В_Настройки()
		{
			Настройки.Сохранить_Int32("Selected_Language", (Int32)Перевод.Выбранный_Язык);
		}
	}
}
