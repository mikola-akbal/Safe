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
						Пункт_Меню_Добавить_Вложенную_Папку =
						new ToolStripMenuItem();

						Пункт_Меню_Добавить_Вложенную_Папку.Text = $"Добавить вложенную папку";

						Пункт_Меню_Добавить_Вложенную_Папку.Image = Properties.Resources.Папка_16;

						Пункт_Меню_Добавить_Вложенную_Папку.Click += delegate (object sender, EventArgs e) { Добавить_Вложенную_Папку(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Вложенную_Папку);




						var
						Пункт_Меню_Добавить_Вложенную_Запись =
						new ToolStripMenuItem();

						Пункт_Меню_Добавить_Вложенную_Запись.Text = $"Добавить вложенную запись";

						Пункт_Меню_Добавить_Вложенную_Запись.Image = Properties.Resources.Запись_16;

						Пункт_Меню_Добавить_Вложенную_Запись.Click += delegate (object sender, EventArgs e) { Добавить_Вложенную_Запись(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Вложенную_Запись);




						Контекстное_Меню.Items.Add(new ToolStripSeparator());




						var
						Пункт_Меню_Переместить_Папку =
						new ToolStripMenuItem();

						Пункт_Меню_Переместить_Папку.Text = $"Переместить папку";

						Пункт_Меню_Переместить_Папку.Image = Properties.Resources.Переместить_16;

						Пункт_Меню_Переместить_Папку.Click += delegate (object sender, EventArgs e) { Переместить_Папку(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Переместить_Папку);




						Контекстное_Меню.Items.Add(new ToolStripSeparator());




						var
						Пункт_Меню_Удалить_Папку =
						new ToolStripMenuItem();

						Пункт_Меню_Удалить_Папку.Text = $"Удалить папку";

						Пункт_Меню_Удалить_Папку.Image = Properties.Resources.Удалить_16;

						Пункт_Меню_Удалить_Папку.Click += delegate (object sender, EventArgs e) { Удалить_Папку(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Папку);




						ContextMenuStrip =
						Контекстное_Меню;
					}
				}
			}
		}
	}
}
