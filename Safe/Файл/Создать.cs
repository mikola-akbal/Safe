namespace Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Создаёт Файл, если он не существует.
		/// Если существует - выбрасывает исключение.
		/// </summary>
		public
		static
		void
		Создать()
		{
			if (Существует == true)
			{
				throw
				new
				Exception("Файл Сейфа существует. Новый Файл не создан во избежание потери данных.");
			}




			var
			Данные =
			new Сущности.Данные();




			Сохранить
			(
				Данные:		Данные,
				Пароль:		String.Empty
			);
		}
	}
}
