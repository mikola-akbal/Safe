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
					Workset.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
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




					if (Workset.Строковый_Секрет.Имя_Изменено(Id_Строкового_Секрета))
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




					if (Workset.Строковый_Секрет.Значение_Изменено(Id_Строкового_Секрета))
					{
						if (TextBox_Значение.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Значение.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Значение.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Значение.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Значение не изменено
					else
					{
						if (TextBox_Значение.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Значение.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Значение.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Значение.BackColor = Цвета.TextBox.Неизменённый.Фон;
						}
					}




					if (Workset.Строковый_Секрет.Комментарий_Изменён(Id_Строкового_Секрета))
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
