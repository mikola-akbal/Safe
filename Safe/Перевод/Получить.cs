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
		/// Получает перевод для указанной строки на русском языке
		/// </summary>
		/// <param name="Русский">Строка на русском языке</param>
		/// <returns>Переведенная строка</returns>
		public
		static
		string
		Получить(string Русский)
		{
			if (Перевод.Выбранный_Язык == Перевод.Язык.Русский)
			{
				return
				Русский;
			}
			else if (Перевод.Выбранный_Язык == Перевод.Язык.Português)
			{
				return
				Português.Получить(Русский);
			}
			else if (Перевод.Выбранный_Язык == Перевод.Язык.Українська)
			{
				return
				Українська.Получить(Русский);
			}
			else if (Перевод.Выбранный_Язык == Перевод.Язык.English)
			{
				return
				English.Получить(Русский);
			}
			else
			{
				throw
				new
				Exception("Unsupported language");
			}
		}
	}
}
