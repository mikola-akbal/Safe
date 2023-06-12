using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeNode_Папка
			{
				private
				void
				Установить_Контекстное_Меню(Сущности.Папка Папка)
				{
					var
					Контекстное_Меню =
					new ContextMenuStrip();




					var
					Пункт_Меню =
					new ToolStripMenuItem();

					Пункт_Меню.Text = $"Удалить папку";

					Пункт_Меню.Image = Properties.Resources.Удалить_Папку_16;

					Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить(); };

					Контекстное_Меню.Items.Add(Пункт_Меню);




					ContextMenuStrip =
					Контекстное_Меню;
				}
			}
		}
	}
}
