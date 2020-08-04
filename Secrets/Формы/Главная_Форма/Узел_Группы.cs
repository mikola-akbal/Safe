using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		/// <summary>
		/// Находит в поле Данных узел Группы.
		/// Если не находит - возвращает null.
		/// </summary>
		private TreeNode Узел_Группы(Группа Группа)
		{
			if (Группа == null)
			{
				return null;
			}




			for (int Индекс_Группы = 0; Индекс_Группы < Поле_Данных.Nodes.Count; Индекс_Группы++)
			{
				var Узел_Группы = Поле_Данных.Nodes[Индекс_Группы];

				if (Узел_Группы.Tag == Группа)
				{
					return Узел_Группы;
				}
			}




			return null;
		}
	}
}
