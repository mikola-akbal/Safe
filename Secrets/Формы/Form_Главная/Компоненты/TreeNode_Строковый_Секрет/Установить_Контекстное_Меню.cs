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
			TreeNode_Строковый_Секрет
			{
				private
				void
				Установить_Контекстное_Меню()
				{
					var
					Контекстное_Меню =
					new ContextMenuStrip();




					var
					Пункт_Меню_Удалить_Строковый_Секрет =
					new ToolStripMenuItem();

					Пункт_Меню_Удалить_Строковый_Секрет.Text = $"Удалить строковый секрет";

					Пункт_Меню_Удалить_Строковый_Секрет.Image = Properties.Resources.Удалить_16;

					Пункт_Меню_Удалить_Строковый_Секрет.Click += delegate (object sender, EventArgs e) { Удалить_Строковый_Секрет(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Строковый_Секрет);




					ContextMenuStrip =
					Контекстное_Меню;
				}
			}
		}
	}
}
