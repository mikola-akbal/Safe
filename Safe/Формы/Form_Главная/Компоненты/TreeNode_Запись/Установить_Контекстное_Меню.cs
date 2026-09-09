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
			TreeNode_Запись
			{
				private
				void
				Установить_Контекстное_Меню()
				{
					var
					Контекстное_Меню =
					new
					ContextMenuStrip();




					var
					Пункт_Меню_Создать_Копию_Записи =
					new
					ToolStripMenuItem();

					Пункт_Меню_Создать_Копию_Записи.Text = Перевод.Получить("Создать копию Записи");

					Пункт_Меню_Создать_Копию_Записи.Image = Properties.Resources.Копировать_16;

					Пункт_Меню_Создать_Копию_Записи.Click += delegate (object sender, EventArgs e) { Создать_Копию_Записи(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Создать_Копию_Записи);




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Переместить_Запись =
					new
					ToolStripMenuItem();

					Пункт_Меню_Переместить_Запись.Text = Перевод.Получить("Переместить Запись");

					Пункт_Меню_Переместить_Запись.Image = Properties.Resources.Переместить_16;

					Пункт_Меню_Переместить_Запись.Click += delegate (object sender, EventArgs e) { Переместить_Запись(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Переместить_Запись);




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Удалить_Запись =
					new
					ToolStripMenuItem();

					Пункт_Меню_Удалить_Запись.Text = Перевод.Получить("Удалить Запись");

					Пункт_Меню_Удалить_Запись.Image = Properties.Resources.Удалить_16;

					Пункт_Меню_Удалить_Запись.Click += delegate (object sender, EventArgs e) { Удалить_Запись(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Запись);




					ContextMenuStrip =
					Контекстное_Меню;
				}
			}
		}
	}
}
