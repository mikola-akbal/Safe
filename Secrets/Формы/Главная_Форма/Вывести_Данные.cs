namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Вывести_Данные()
		{
			Метка_Последнего_Сохранения.Text = Данные.Последнее_Сохранение.ToString("yyyy.MM.dd HH:mm:ss");




			Поле_Данных.SuspendLayout();

			Поле_Данных.Nodes.Clear();

			foreach (var Группа in Данные.Группы)
			{
				var Узел_Группы = Вывести_Группу(Группа);

				foreach (var Запись in Группа.Записи)
				{
					Вывести_Запись(Узел_Группы, Запись);
				}
			}

			Поле_Данных.ResumeLayout();
		}
	}
}
