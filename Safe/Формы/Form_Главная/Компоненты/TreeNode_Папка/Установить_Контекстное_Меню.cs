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
			TreeNode_Папка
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
					Пункт_Меню_Добавить_Вложенную_Папку =
					new
					ToolStripMenuItem();

					Пункт_Меню_Добавить_Вложенную_Папку.Text = Перевод.Получить("Добавить Вложенную Папку");

					Пункт_Меню_Добавить_Вложенную_Папку.Image = Properties.Resources.Папка_16;

					Пункт_Меню_Добавить_Вложенную_Папку.Click += delegate (object sender, EventArgs e) { Добавить_Вложенную_Папку(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Вложенную_Папку);




					var
					Пункт_Меню_Добавить_Вложенную_Запись =
					new
					ToolStripMenuItem();

					Пункт_Меню_Добавить_Вложенную_Запись.Text = Перевод.Получить("Добавить Вложенную Запись");

					Пункт_Меню_Добавить_Вложенную_Запись.Image = Properties.Resources.Запись_16;

					Пункт_Меню_Добавить_Вложенную_Запись.Click += delegate (object sender, EventArgs e) { Добавить_Вложенную_Запись(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Добавить_Вложенную_Запись);




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Создать_Копию_Папки =
					new
					ToolStripMenuItem();

					Пункт_Меню_Создать_Копию_Папки.Text = Перевод.Получить("Создать копию Папки");

					Пункт_Меню_Создать_Копию_Папки.Image = Properties.Resources.Копировать_16;

					Пункт_Меню_Создать_Копию_Папки.Click += delegate (object sender, EventArgs e) { Создать_Копию_Папки(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Создать_Копию_Папки);




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Переместить_Папку =
					new
					ToolStripMenuItem();

					Пункт_Меню_Переместить_Папку.Text = Перевод.Получить("Переместить Папку");

					Пункт_Меню_Переместить_Папку.Image = Properties.Resources.Переместить_16;

					Пункт_Меню_Переместить_Папку.Click += delegate (object sender, EventArgs e) { Переместить_Папку(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Переместить_Папку);




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Удалить_Папку =
					new
					ToolStripMenuItem();

					Пункт_Меню_Удалить_Папку.Text = Перевод.Получить("Удалить Папку");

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
