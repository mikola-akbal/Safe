namespace Safe.Формы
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
				Button_Имя_Выбор_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание();




					Имя_Выбор();
				}




				private
				void
				Button_Значение_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание();




					string
					Значение =
					TextBox_Значение.Text;




					if (Значение == null ||
						Значение == String.Empty)
					{
						Clipboard.Clear();

						return;
					}




					Clipboard.SetText(Значение);
				}




				private
				void
				Button_Значение_Выбор_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание();




					Значение_Выбор();
				}




				private
				void
				Button_Значение_Видимость_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание();




					if (TextBox_Значение.PasswordChar == 0)
					{
						TextBox_Значение.PasswordChar = Char_Скрытый_Символ;
					}
					else
					{
						TextBox_Значение.PasswordChar = (Char)0;
					}
				}




				private
				void
				Button_Генерирование_Пароля_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание();




					var
					Form_Генерирование_Пароля =
					new Form_Генерирование_Пароля(Id_Строкового_Секрета);




					Form_Генерирование_Пароля.ShowDialog();
				}
			}
		}
	}
}
