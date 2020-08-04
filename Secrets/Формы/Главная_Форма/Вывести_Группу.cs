using System.Drawing;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Вывести_Группу(Группа Группа)
		{
			var Узел_Группы = Поле_Данных.Nodes.Add(Группа.Имя);

			Узел_Группы.Tag = Группа;

			Узел_Группы.ForeColor = Color.Navy;




			Установить_Контекстное_Меню_Группы(Группа);




			foreach (var Запись in Группа.Записи)
			{
				Вывести_Запись(Узел_Группы, Запись);
			}
		}
	}
}
