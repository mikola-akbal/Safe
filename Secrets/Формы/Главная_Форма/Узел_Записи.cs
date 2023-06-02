using System;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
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




			for (int Индекс_Папки = 0; Индекс_Папки < Поле_Данных.Nodes.Count; Индекс_Папки++)
			{
				var Узел_Папки = Поле_Данных.Nodes[Индекс_Папки];

				for (int Индекс_Записи = 0; Индекс_Записи < Узел_Папки.Nodes.Count; Индекс_Записи++)
				{
					var Узел_Записи = Узел_Папки.Nodes[Индекс_Записи];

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
