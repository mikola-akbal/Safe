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
			TreeView_Папки_И_Записи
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
						Пункт_Меню_Переместить_Запись =
						new ToolStripMenuItem();

						Пункт_Меню_Переместить_Запись.Text = $"Переместить запись";

						Пункт_Меню_Переместить_Запись.Image = Properties.Resources.Переместить_16;

						Пункт_Меню_Переместить_Запись.Click += delegate (object sender, EventArgs e) { Переместить_Запись(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Переместить_Запись);




						Контекстное_Меню.Items.Add(new ToolStripSeparator());




						var
						Пункт_Меню_Удалить_Запись =
						new ToolStripMenuItem();

						Пункт_Меню_Удалить_Запись.Text = $"Удалить запись";

						Пункт_Меню_Удалить_Запись.Image = Properties.Resources.Удалить_16;

						Пункт_Меню_Удалить_Запись.Click += delegate (object sender, EventArgs e) { Удалить(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Запись);




						ContextMenuStrip =
						Контекстное_Меню;
					}
				}
			}
		}
	}
}
