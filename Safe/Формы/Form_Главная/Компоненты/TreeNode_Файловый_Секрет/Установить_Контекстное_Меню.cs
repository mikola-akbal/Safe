namespace
Safe.Формы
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
			TreeNode_Файловый_Секрет
			{
				private
				void
				Установить_Контекстное_Меню()
				{
					var
					Контекстное_Меню =
					new ContextMenuStrip();




					var
					Пункт_Меню_Удалить_Файловый_Секрет =
					new ToolStripMenuItem();

					Пункт_Меню_Удалить_Файловый_Секрет.Text = Перевод.Получить("Удалить Файловый Секрет");

					Пункт_Меню_Удалить_Файловый_Секрет.Image = Properties.Resources.Удалить_16;

					Пункт_Меню_Удалить_Файловый_Секрет.Click += delegate (object sender, EventArgs e) { Удалить_Файловый_Секрет(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Файловый_Секрет);




					ContextMenuStrip =
					Контекстное_Меню;
				}
			}
		}
	}
}
