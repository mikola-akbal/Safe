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
			Panel_Папка
			{
				public
				void
				Отобразить()
				{
					var
					Папка =
					Workset.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					Отображение = true;

					SuspendLayout();




					if (TextBox_Имя.Text != Папка.Имя)
					{
						TextBox_Имя.Text = Папка.Имя.Полная_Копия();
					}




					if (TextBox_Комментарий.Text != Папка.Комментарий)
					{
						TextBox_Комментарий.Text = Папка.Комментарий.Полная_Копия();
					}




					if (Workset.Папка.Имя_Изменено(Id_Папки))
					{
						if (TextBox_Имя.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Имя.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Имя.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Имя.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Имя не изменено
					else
					{
						if (TextBox_Имя.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Имя.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Имя.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Имя.BackColor = Цвета.TextBox.Неизменённый.Фон;
						}
					}




					if (Workset.Папка.Комментарий_Изменён(Id_Папки))
					{
						if (TextBox_Комментарий.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Комментарий.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Комментарий.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Комментарий.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Комментарий не изменён
					else
					{
						if (TextBox_Комментарий.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Комментарий.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Комментарий.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Комментарий.BackColor = Цвета.TextBox.Неизменённый.Фон;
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
