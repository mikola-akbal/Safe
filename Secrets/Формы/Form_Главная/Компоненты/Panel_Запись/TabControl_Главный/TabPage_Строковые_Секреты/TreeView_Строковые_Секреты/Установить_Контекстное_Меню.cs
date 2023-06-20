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
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
						{
							private
							void
							Установить_Контекстное_Меню()
							{
								var
								Контекстное_Меню =
								new ContextMenuStrip();




								var
								Пункт_Меню_Добавить_Строковый_Секрет =
								new ToolStripMenuItem();

								Пункт_Меню_Добавить_Строковый_Секрет.Text = $"Добавить строковый секрет";

								Пункт_Меню_Добавить_Строковый_Секрет.Image = Properties.Resources.Строковый_Секрет_16;

								Пункт_Меню_Добавить_Строковый_Секрет.Click += delegate (object sender, EventArgs e) { Добавить_Строковый_Секрет(); };

								Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Строковый_Секрет);




								ContextMenuStrip =
								Контекстное_Меню;
							}
						}
					}
				}
			}
		}
	}
}
