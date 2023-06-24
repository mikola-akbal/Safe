using System;




namespace Секреты
{
	public
	static
	partial
	class
	Хранилище
	{
		/// <summary>
		/// Создаёт Хранилище, если оно не существует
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
				Exception($"Хранилище существует. Новое Хранилище не создано во избежание потери данных.");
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
