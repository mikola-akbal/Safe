using System;
using System.Windows.Forms;




namespace Секреты.Компоненты
{
	public
	partial
	class
	TreeNode_Запись
	{
		private
		void
		Установить_Контекстное_Меню(Сущности.Запись Запись)
		{
			var
			Контекстное_Меню =
			new ContextMenuStrip();




			var
			Пункт_Меню =
			new ToolStripMenuItem();

			Пункт_Меню.Text = $"Удалить запись";

			Пункт_Меню.Image = Properties.Resources.Удалить_Запись_16;

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить(); };

			Контекстное_Меню.Items.Add(Пункт_Меню);




			ContextMenuStrip =
			Контекстное_Меню;
		}
	}
}
