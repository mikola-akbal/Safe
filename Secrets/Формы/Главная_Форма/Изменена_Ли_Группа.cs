namespace Секреты
{
	public partial class Главная_Форма
	{
		private bool Изменена_Ли_Группа(Группа Группа)
		{
			var Неизменённая_Группа = Соответствующая_Неизменённая_Группа(Группа);

			if (Неизменённая_Группа == null)
			{
				return true;
			}

			if (Группа.Одинаковая(Неизменённая_Группа))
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
