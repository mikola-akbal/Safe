using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private TreeNode Вывести_Запись(TreeNode Узел_Группы, Запись Запись)
		{
			var Узел_Записи = Узел_Группы.Nodes.Add(Запись.Имя);

			Узел_Записи.Tag = Запись;

			Узел_Записи.ForeColor = Color.Green;




			Установить_Контекстное_Меню_Записи(Запись);




			return Узел_Записи;
		}
	}
}
