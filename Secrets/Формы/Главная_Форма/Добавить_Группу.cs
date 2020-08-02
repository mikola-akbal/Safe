using System;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Добавить_Группу()
		{
			string Имя = Форма_Имени_Группы.Выбрать_Имя();

			if (Имя == null)
			{
				return;
			}




			var Группа = new Группа();

			Группа.Id = Guid.NewGuid();

			Группа.Имя = Имя;

			Данные.Группы.Add(Группа);

			Вывести_Группу(Группа);
		}
	}
}
