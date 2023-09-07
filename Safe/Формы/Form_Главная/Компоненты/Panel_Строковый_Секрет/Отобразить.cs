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
			Panel_Строковый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					bool
					Строковый_Секрет_Соответствует_Фильтру =
					Строковый_Секрет.Соответствует_Фильтру(Form_Главная.Фильтр);




					if (Строковый_Секрет_Соответствует_Фильтру == false)
					{
						// Panel_Строковый_Секрет ещё не добавлена в форму
						// Этот вызов Отобразить() производится конструктором

						if (Parent == null)
						{
							return;
						}




						if ((Parent is SplitterPanel) == false)
						{
							throw
							new
							Exception($"Родителем Panel_Строковый_Секрет должна быть SplitterPanel. Тип = {Parent.GetType().FullName}.");
						}




						var
						SplitterPanel =
						Parent as SplitterPanel;




						SplitterPanel.SuspendLayout();

						SplitterPanel.Controls.Clear();

						SplitterPanel.ResumeLayout();




						return;
					}




					Отображение = true;

					SuspendLayout();




					if (TextBox_Имя.Text != Строковый_Секрет.Имя)
					{
						TextBox_Имя.Text = Строковый_Секрет.Имя.Полная_Копия();
					}




					if (Строковый_Секрет.Видимость == true)
					{
						if (PictureBox_Значение_Видимость.Image != Properties.Resources.Открытый_Глаз_16)
						{
							PictureBox_Значение_Видимость.Image = Properties.Resources.Открытый_Глаз_16;
						}

						if (TextBox_Значение.PasswordChar != (Char)0)
						{
							TextBox_Значение.PasswordChar = (Char)0;
						}
					}
					else
					{
						if (PictureBox_Значение_Видимость.Image != Properties.Resources.Закрытый_Глаз_16)
						{
							PictureBox_Значение_Видимость.Image = Properties.Resources.Закрытый_Глаз_16;
						}

						if (TextBox_Значение.PasswordChar != Char_Скрытый_Символ)
						{
							TextBox_Значение.PasswordChar = Char_Скрытый_Символ;
						}
					}




					if (TextBox_Значение.Text != Строковый_Секрет.Значение)
					{
						TextBox_Значение.Text = Строковый_Секрет.Значение.Полная_Копия();
					}




					if (TextBox_Комментарий.Text != Строковый_Секрет.Комментарий)
					{
						TextBox_Комментарий.Text = Строковый_Секрет.Комментарий.Полная_Копия();
					}




					if (Строковый_Секрет.Генерирование_Пароля != null)
					{
						if (Button_Генерирование_Пароля.Image != Properties.Resources.Зелёные_Нули_И_Единицы_16)
						{
							Button_Генерирование_Пароля.Image = Properties.Resources.Зелёные_Нули_И_Единицы_16;
						}




						if (Button_Генерирование_Пароля.ContextMenuStrip == null)
						{
							var
							Контекстное_Меню =
							new ContextMenuStrip();




							var
							Пункт_Меню_Удалить_Генерирование_Пароля =
							new ToolStripMenuItem();

							Пункт_Меню_Удалить_Генерирование_Пароля.Text = $"Удалить генерирование пароля";

							Пункт_Меню_Удалить_Генерирование_Пароля.Image = Properties.Resources.Удалить_16;

							Пункт_Меню_Удалить_Генерирование_Пароля.Click += delegate (object sender, EventArgs e) { Удалить_Генерирование_Пароля(); };

							Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Генерирование_Пароля);




							Button_Генерирование_Пароля.ContextMenuStrip =
							Контекстное_Меню;
						}
					}
					// Строковый_Секрет.Генерирование_Пароля == null
					else
					{
						if (Button_Генерирование_Пароля.Image != Properties.Resources.Серые_Нули_И_Единицы_16)
						{
							Button_Генерирование_Пароля.Image = Properties.Resources.Серые_Нули_И_Единицы_16;
						}

						if (Button_Генерирование_Пароля.ContextMenuStrip != null)
						{
							Button_Генерирование_Пароля.ContextMenuStrip = null;
						}
					}




					ResumeLayout();

					Отображение = false;
				}




				/// <summary>
				/// Флаг, показывающий, что изменения производятся функцией Отобразить()
				/// </summary>
				private
				bool
				Отображение =
				false;
			}
		}
	}
}
