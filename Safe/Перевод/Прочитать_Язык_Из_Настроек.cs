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
		/// Читает выбранный язык из настроек приложения
		/// </summary>
		public
		static
		void
		Прочитать_Язык_Из_Настроек()
		{
			Int32?
			Selected_Language =
			Настройки.Прочитать_Int32("Selected.Language");

			if (Selected_Language == null)
			{
				return;
			}

			if (Selected_Language != (Int32)Язык.Русский &&
				Selected_Language != (Int32)Язык.Português &&
				Selected_Language != (Int32)Язык.Українська &&
				Selected_Language != (Int32)Язык.English)
			{
				Настройки.Удалить("Selected.Language");

				return;
			}

			Перевод.Выбранный_Язык = (Язык)Selected_Language;
		}
	}
}
