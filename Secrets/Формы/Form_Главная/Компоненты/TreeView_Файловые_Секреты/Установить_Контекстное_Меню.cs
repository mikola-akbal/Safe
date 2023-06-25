using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeView_Файловые_Секреты
			{
				private
				void
				Установить_Контекстное_Меню()
				{
					var
					Контекстное_Меню =
					new ContextMenuStrip();




					var
					Пункт_Меню_Добавить_Файловый_Секрет =
					new ToolStripMenuItem();

					Пункт_Меню_Добавить_Файловый_Секрет.Text = $"Добавить файловый секрет";

					Пункт_Меню_Добавить_Файловый_Секрет.Image = Properties.Resources.Файловый_Секрет_16;

					Пункт_Меню_Добавить_Файловый_Секрет.Click += delegate (object sender, EventArgs e) { Добавить_Файловый_Секрет(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Файловый_Секрет);




					ContextMenuStrip =
					Контекстное_Меню;
				}
			}
		}
	}
}
