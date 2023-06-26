using System;




namespace Сейф
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Создаёт Файл Сейфа, если он не существует.
		/// Если существует - выбрасывает исключение.
		/// </summary>
		public
		static
		void
		Создать()
		{
			if (Существует)
			{
				throw
				new
				Exception($"Файл Сейфа существует. Новый файл не создан во избежание потери данных.");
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
