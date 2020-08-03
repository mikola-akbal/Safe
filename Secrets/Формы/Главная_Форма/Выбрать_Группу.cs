using System;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Выбрать_Группу(Группа Группа)
		{
			for (int Индекс_Группы = 0; Индекс_Группы < Поле_Данных.Nodes.Count; Индекс_Группы++)
			{
				var Узел_Группы = Поле_Данных.Nodes[Индекс_Группы];

				if (Узел_Группы.Tag == Группа)
				{
					Поле_Данных.SelectedNode = Узел_Группы;

					return;
				}
			}

			throw new Exception($"В форме не найдена Группа, Id = {Группа.Id}, Имя = {Группа.Имя}");
		}
	}
}
