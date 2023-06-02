using System;
using System.Drawing;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private void Вывести_Запись(TreeNode Узел_Папки, Запись Запись)
		{
			var Узел_Записи = Узел_Папки.Nodes.Add(Запись.Имя);

			Узел_Записи.Tag = Запись;

			Узел_Записи.ForeColor = Color.Green;




			Установить_Контекстное_Меню_Записи(Запись);
		}
	}
}
