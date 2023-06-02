using System;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		void
		Добавить_Папку()
		{
			string Имя = Форма_Имени_Папки.Выбрать_Имя();

			if (Имя == null)
			{
				return;
			}




			if (string.IsNullOrWhiteSpace(Имя))
			{
				Имя = "Новая папка";
			}

			var Папка = new Папка();

			Папка.Id = Guid.NewGuid();

			Папка.Имя = Имя;

			Изменяемые_Данные.Папки.Add(Папка);

			Вывести_Папку(Папка);

			Подсветка_Папки_В_Форме(Папка);

			Выбрать_Папку(Папка);
		}
	}
}
