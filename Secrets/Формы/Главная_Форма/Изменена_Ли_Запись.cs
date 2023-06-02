namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private bool Изменена_Ли_Запись(Запись Запись)
		{
			var Неизменённая_Запись = Соответствующая_Неизменённая_Запись(Запись);

			if (Неизменённая_Запись == null)
			{
				return true;
			}

			if (Запись.Одинаковая(Неизменённая_Запись))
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
