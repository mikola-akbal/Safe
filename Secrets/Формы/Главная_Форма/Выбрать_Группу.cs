using System;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Выбрать_Группу(Группа Группа)
		{
			var Узел_Группы = this.Узел_Группы(Группа);

			Поле_Данных.SelectedNode = Узел_Группы;
		}
	}
}
