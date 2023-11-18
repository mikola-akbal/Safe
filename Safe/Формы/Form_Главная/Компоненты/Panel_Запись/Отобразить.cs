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
			Panel_Запись
			{
				public
				void
				Отобразить()
				{
					var
					Запись =
					Workset.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					Отображение = true;

					SuspendLayout();




					if (TextBox_Имя.Text != Запись.Имя)
					{
						TextBox_Имя.Text = Запись.Имя.Полная_Копия();
					}




					if (TextBox_Комментарий.Text != Запись.Комментарий)
					{
						TextBox_Комментарий.Text = Запись.Комментарий.Полная_Копия();
					}




					if (Workset.Запись.Имя_Изменено(Id_Записи))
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




					if (Workset.Запись.Комментарий_Изменён(Id_Записи))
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
