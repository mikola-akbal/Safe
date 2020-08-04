using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		/// <summary>
		/// Находит в поле Данных узел Записи.
		/// Если не находит - возвращает null.
		/// </summary>
		private TreeNode Узел_Записи(Запись Запись)
		{
			if (Запись == null)
			{
				return null;
			}




			for (int Индекс_Группы = 0; Индекс_Группы < Поле_Данных.Nodes.Count; Индекс_Группы++)
			{
				var Узел_Группы = Поле_Данных.Nodes[Индекс_Группы];

				for (int Индекс_Записи = 0; Индекс_Записи < Узел_Группы.Nodes.Count; Индекс_Записи++)
				{
					var Узел_Записи = Узел_Группы.Nodes[Индекс_Записи];

					if (Узел_Записи.Tag == Запись)
					{
						return Узел_Записи;
					}
				}
			}




			return null;
		}
	}
}
