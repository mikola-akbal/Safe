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
				private
				void
				Button_Имя_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Буфер_Обмена.Поместить_Текст(TextBox_Имя.Text);
				}




				private
				void
				Button_Имя_Вставить_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					if (Clipboard.ContainsText())
					{
						string
						Текст =
						Clipboard.GetText(format: TextDataFormat.UnicodeText);




						TextBox_Имя.Text = Текст;
					}
				}




				private
				void
				Button_Имя_Выбор_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Имя_Выбор();
				}




				private
				void
				Button_Значение_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					if (TextBox_Значение.PasswordChar == Char_Скрытый_Символ)
					{
						Буфер_Обмена.Поместить_Текст_На_Время
						(
							Текст:				TextBox_Значение.Text,
							Миллисекунды:		15 * 1000
						);
					}
					else
					{
						Буфер_Обмена.Поместить_Текст(TextBox_Значение.Text);
					}
				}




				private
				void
				Button_Значение_Выбор_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Значение_Выбор();
				}




				private
				void
				Button_Генерирование_Пароля_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					var
					Form_Генерирование_Пароля =
					new Form_Генерирование_Пароля(Id_Строкового_Секрета);




					Form_Генерирование_Пароля.ShowDialog();
				}




				private
				void
				Button_Значение_Вставить_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					if (Clipboard.ContainsText())
					{
						string
						Текст =
						Clipboard.GetText(format: TextDataFormat.UnicodeText);




						TextBox_Значение.Text = Текст;
					}
				}
			}
		}
	}
}
