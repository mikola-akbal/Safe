namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Вывести_Данные()
		{
			Вывести_Последнее_Сохранение();




			Поле_Данных.SuspendLayout();

			Поле_Данных.Nodes.Clear();

			foreach (var Группа in Данные.Группы)
			{
				Вывести_Группу(Группа);
			}

			Поле_Данных.ResumeLayout();




			Подсветка_Данных_В_Форме();
		}
	}
}
