namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		bool
		Изменена_Ли_Папка(Папка Папка)
		{
			var Неизменённая_Папка = Соответствующая_Неизменённая_Папка(Папка);

			if (Неизменённая_Папка == null)
			{
				return true;
			}

			if (Папка.Одинаковая(Неизменённая_Папка))
			{
				return false;
			}
			else
			{
				return true;
			}
		}
	}
}
