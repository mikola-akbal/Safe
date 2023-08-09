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
					Form_Напоминание.Напоминание(this);




					Имя_Выбор();
				}




				private
				void
				Button_Значение_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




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
					Form_Напоминание.Напоминание(this);




					Значение_Выбор();
				}




				private
				void
				Button_Значение_Видимость_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					Строковый_Секрет.Видимость = !Строковый_Секрет.Видимость;




					Отобразить();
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
