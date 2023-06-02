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
		/// Находит в поле Данных узел Папки.
		/// Если не находит - возвращает null.
		/// </summary>
		private
		TreeNode
		Узел_Папки(Папка Папка)
		{
			if (Папка == null)
			{
				return null;
			}




			for (int Индекс_Папки = 0; Индекс_Папки < Поле_Данных.Nodes.Count; Индекс_Папки++)
			{
				var Узел_Папки = Поле_Данных.Nodes[Индекс_Папки];

				if (Узел_Папки.Tag == Папка)
				{
					return Узел_Папки;
				}
			}




			return null;
		}
	}
}
