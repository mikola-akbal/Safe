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




			var Контекстное_Меню = new ContextMenuStrip();

			var Пункт_Меню = Контекстное_Меню.Items.Add("Переместить запись в другую группу");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Переместить_Запись(Запись); };

			Контекстное_Меню.Items.Add("-");

			Пункт_Меню = Контекстное_Меню.Items.Add("Удалить запись");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Запись(Запись); };

			Узел_Записи.ContextMenuStrip = Контекстное_Меню;




			return Узел_Записи;
		}
	}
}
